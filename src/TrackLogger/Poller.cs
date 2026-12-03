using Microsoft.Extensions.Logging;

namespace TrackLogger;

public static class Poller
{
    public static async Task RunAsync(
        Func<CancellationToken, Task> work,
        TimeSpan interval,
        TimeProvider timeProvider,
        ILogger logger,
        CancellationToken ct)
    {
        using var timer = new PeriodicTimer(interval, timeProvider);
        try
        {
            do
            {
                try
                {
                    await work(ct);
                }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    logger.LogError(ex, "Poll failed; will try again in {Interval}", interval);
                }
            }
            while (await timer.WaitForNextTickAsync(ct));
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Normal shutdown (Ctrl+C)
        }
    }
}