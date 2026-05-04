using Cronos;
using DigiSeva.Api.Interface.Service;
using DigiSeva.Application.Interface.Payments;
using DigiSeva.Application.Interface.Pg;
using DigiSeva.Domain.Config;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiSeva.Application.BackgroundServices;

public class PgStatusCheckCashFreeBackgroundService : BackgroundService
{
    private readonly ILogger<PgStatusCheckCashFreeBackgroundService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly BackgroundServiceConfig _backgroundServiceConfig;

    public PgStatusCheckCashFreeBackgroundService(ILogger<PgStatusCheckCashFreeBackgroundService> logger,
        IServiceProvider serviceProvider,
        BackgroundServiceConfig backgroundServiceConfig)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _backgroundServiceConfig = backgroundServiceConfig;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (_backgroundServiceConfig.Smrzfr.Enabled)
        {
            // Example: every 5 minutes -> "*/5 * * * *"
            var cronExpression = CronExpression.Parse(_backgroundServiceConfig.CashFree.Schedule);
            var timeZoneInfo = TimeZoneInfo.Local;

            while (!stoppingToken.IsCancellationRequested)
            {
                var next = cronExpression.GetNextOccurrence(DateTimeOffset.Now, timeZoneInfo);
                if (next.HasValue)
                {
                    var delay = next.Value - DateTimeOffset.Now;
                    if (delay.TotalMilliseconds > 0)
                        await Task.Delay(delay, stoppingToken);

                    try
                    {
                        // _logger.LogInformation("PgStatusCheckSMRZFRBackgroundService: Cron job executed at: {time}", DateTimeOffset.Now);
                        await CheckTxnStatus();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "PgStatusCheckSMRZFRBackgroundService: Error running cron job");
                    }
                }
            }
        }
    }

    private async Task CheckTxnStatus()
    {
        using (var scope = _serviceProvider.CreateScope())
        {
            var cashfreePgServiceService = scope.ServiceProvider.GetRequiredService<ICashfreePgService>();
            // Your actual job logic
            await cashfreePgServiceService.PaymentStausCheckCashFreeAsync();
            // _logger.LogInformation("PgStatusCheckSMRZFRBackgroundService: Running background task at {time}", DateTimeOffset.Now);
        }
    }
}
