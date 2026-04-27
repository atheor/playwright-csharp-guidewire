using System.Net.Http.Headers;
using System.Text;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using PlaywrightGuidewire.Infrastructure.Config;
using PlaywrightGuidewire.Infrastructure.Helpers;
using PlaywrightGuidewire.Infrastructure.Models.D365;
using PlaywrightGuidewire.Services.Interfaces;

namespace PlaywrightGuidewire.Services.D365;

/// <summary>
/// Communicates with Microsoft D365 via SOAP (Organization Service).
/// All XML construction is delegated to SoapEnvelopeBuilder.
/// </summary>
public sealed class D365SoapService : ID365Service
{
    private readonly HttpClient _httpClient;
    private readonly D365Settings _settings;
    private readonly ILogger<D365SoapService> _logger;

    private const string SoapActionPrefix = "http://schemas.microsoft.com/xrm/2011/Contracts/Services/IOrganizationService/";
    private const string IncidentEntityName = "incident";
    private const string AccountEntityName = "account";

    public D365SoapService(
        IHttpClientFactory httpClientFactory,
        D365Settings settings,
        ILogger<D365SoapService> logger)
    {
        _httpClient = httpClientFactory.CreateClient(nameof(D365SoapService));
        _settings = settings;
        _logger = logger;

        ConfigureHttpClient();
    }

    private void ConfigureHttpClient()
    {
        _httpClient.BaseAddress = new Uri(_settings.SoapEndpoint);
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("text/xml"));

        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{_settings.Username}:{_settings.Password}"));
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", credentials);
    }

    public async Task<string> CreateCaseAsync(
        D365CaseModel caseModel,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating D365 case for Guidewire claim {ClaimNumber}", caseModel.GuidewireClaimNumber);

        var attributes = new Dictionary<string, object>
        {
            ["title"] = caseModel.Title,
            ["description"] = caseModel.Description,
            ["new_guidewireclaimpolicynumber"] = caseModel.GuidewireClaimNumber,
            ["prioritycode"] = (int)caseModel.Priority
        };

        var soapBody = SoapEnvelopeBuilder.BuildCreateRequest(IncidentEntityName, attributes);

        var responseXml = await RetryHelper.ExecuteWithRetryAsync(
            () => PostSoapAsync(soapBody, "Execute", cancellationToken),
            logger: _logger);

        var caseId = ExtractIdFromCreateResponse(responseXml);
        _logger.LogInformation("D365 case created: {CaseId}", caseId);
        return caseId;
    }

    public async Task<D365CaseModel?> GetCaseByClaimNumberAsync(
        string claimNumber,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Querying D365 case for Guidewire claim {ClaimNumber}", claimNumber);

        var fetchXml = $@"
            <fetch top='1'>
              <entity name='{IncidentEntityName}'>
                <attribute name='incidentid'/>
                <attribute name='title'/>
                <attribute name='description'/>
                <attribute name='statuscode'/>
                <attribute name='prioritycode'/>
                <filter>
                  <condition attribute='new_guidewireclaimpolicynumber'
                             operator='eq'
                             value='{EscapeXml(claimNumber)}'/>
                </filter>
              </entity>
            </fetch>";

        var soapBody = SoapEnvelopeBuilder.BuildRetrieveMultipleRequest(IncidentEntityName, fetchXml);

        var responseXml = await RetryHelper.ExecuteWithRetryAsync(
            () => PostSoapAsync(soapBody, "Execute", cancellationToken),
            logger: _logger);

        return ParseCaseFromRetrieveResponse(responseXml, claimNumber);
    }

    public async Task UpdateCaseStatusAsync(
        string caseId,
        D365CaseStatus status,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating D365 case {CaseId} to status {Status}", caseId, status);

        var (stateCode, statusCode) = MapToD365StatusCodes(status);
        var soapBody = SoapEnvelopeBuilder.BuildUpdateStatusRequest(
            IncidentEntityName, caseId, stateCode, statusCode);

        await RetryHelper.ExecuteWithRetryAsync(
            () => PostSoapAsync(soapBody, "Execute", cancellationToken),
            logger: _logger);
    }

    public async Task<string> UpsertAccountAsync(
        D365AccountModel accountModel,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Upserting D365 account for policy {PolicyNumber}", accountModel.GuidewirePolicyNumber);

        var attributes = new Dictionary<string, object>
        {
            ["name"] = accountModel.Name,
            ["emailaddress1"] = accountModel.Email,
            ["telephone1"] = accountModel.Phone,
            ["new_guidewirepolicynumber"] = accountModel.GuidewirePolicyNumber
        };

        var soapBody = SoapEnvelopeBuilder.BuildCreateRequest(AccountEntityName, attributes);

        var responseXml = await RetryHelper.ExecuteWithRetryAsync(
            () => PostSoapAsync(soapBody, "Execute", cancellationToken),
            logger: _logger);

        return ExtractIdFromCreateResponse(responseXml);
    }

    public async Task PingAsync(CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync("?wsdl", cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private async Task<XDocument> PostSoapAsync(
        string soapEnvelope,
        string soapAction,
        CancellationToken cancellationToken)
    {
        using var content = new StringContent(soapEnvelope, Encoding.UTF8, "text/xml");
        content.Headers.Add("SOAPAction", $"{SoapActionPrefix}{soapAction}");

        var response = await _httpClient.PostAsync(string.Empty, content, cancellationToken);
        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
        return XDocument.Parse(responseContent);
    }

    private static string ExtractIdFromCreateResponse(XDocument responseXml)
    {
        XNamespace crmNs = "http://schemas.microsoft.com/xrm/2011/Contracts";
        var idElement = responseXml.Descendants(crmNs + "id").FirstOrDefault()
            ?? responseXml.Descendants("id").FirstOrDefault();

        return idElement?.Value ?? throw new InvalidOperationException(
            "Could not extract entity ID from D365 SOAP response.");
    }

    private static D365CaseModel? ParseCaseFromRetrieveResponse(XDocument responseXml, string claimNumber)
    {
        XNamespace crmNs = "http://schemas.microsoft.com/xrm/2011/Contracts";
        var entity = responseXml.Descendants(crmNs + "Entity").FirstOrDefault();
        if (entity is null) return null;

        return new D365CaseModel
        {
            CaseId = entity.Descendants(crmNs + "id").FirstOrDefault()?.Value,
            GuidewireClaimNumber = claimNumber
        };
    }

    private static (int stateCode, int statusCode) MapToD365StatusCodes(D365CaseStatus status) =>
        status switch
        {
            D365CaseStatus.Active => (0, 1),
            D365CaseStatus.Resolved => (1, 5),
            D365CaseStatus.Cancelled => (2, 6),
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
        };

    private static string EscapeXml(string value) =>
        value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
             .Replace("\"", "&quot;").Replace("'", "&apos;");
}
