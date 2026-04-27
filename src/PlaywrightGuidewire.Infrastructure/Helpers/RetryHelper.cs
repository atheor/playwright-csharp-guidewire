using Microsoft.Extensions.Logging;

namespace PlaywrightGuidewire.Infrastructure.Helpers;

public static class RetryHelper
{
    public static async Task<T> ExecuteWithRetryAsync<T>(
        Func<Task<T>> operation,
        int maxAttempts = 3,
        int delayMs = 1000,
        ILogger? logger = null)
    {
        var attempt = 0;
        while (true)
        {
            attempt++;
            try
            {
                return await operation();
            }
            catch (Exception ex) when (attempt < maxAttempts)
            {
                logger?.LogWarning(
                    "Attempt {Attempt}/{MaxAttempts} failed: {Message}. Retrying in {Delay}ms...",
                    attempt, maxAttempts, ex.Message, delayMs);
                await Task.Delay(delayMs);
                delayMs *= 2; // exponential back-off
            }
        }
    }

    public static async Task ExecuteWithRetryAsync(
        Func<Task> operation,
        int maxAttempts = 3,
        int delayMs = 1000,
        ILogger? logger = null)
    {
        await ExecuteWithRetryAsync<bool>(async () =>
        {
            await operation();
            return true;
        }, maxAttempts, delayMs, logger);
    }
}
