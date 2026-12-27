using Microsoft.AspNetCore.SignalR;

public class CounterBackgroundService(IHubContext<CounterHub> hubContext) : BackgroundService
{
    private int _counter = 1;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var count = Interlocked.Increment(ref _counter);
            await hubContext.Clients.All.SendAsync("CounterUpdated", count, stoppingToken);
        }
    }
}
