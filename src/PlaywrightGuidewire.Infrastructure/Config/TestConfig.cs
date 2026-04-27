namespace PlaywrightGuidewire.Infrastructure.Config;

public class TestConfig
{
    public TestSettings TestSettings { get; set; } = new();
    public D365Settings D365Settings { get; set; } = new();
    public BrowserSettings BrowserSettings { get; set; } = new();
}

public class TestSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiBaseUrl { get; set; } = string.Empty;
    public int DefaultTimeout { get; set; } = 30000;
    public CredentialSettings Credentials { get; set; } = new();
}

public class CredentialSettings
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class D365Settings
{
    public string SoapEndpoint { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string OrganizationName { get; set; } = string.Empty;
}

public class BrowserSettings
{
    public string Browser { get; set; } = "Chromium";
    public bool Headless { get; set; } = false;
    public int SlowMo { get; set; } = 0;
    public ViewportSettings Viewport { get; set; } = new();
    public string[]? IgnoreHttpsErrors { get; set; }
}

public class ViewportSettings
{
    public int Width { get; set; } = 1920;
    public int Height { get; set; } = 1080;
}
