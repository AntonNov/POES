using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using VoltageRegulatorApp.Data;
using VoltageRegulatorApp.Hubs;
using VoltageRegulatorApp.Models;

namespace VoltageRegulatorApp.Services;

/// <summary>
/// Раз в секунду генерирует телеметрию по каждому стабилизатору и рассылает
/// её подписанным клиентам через SignalR-группы.
/// </summary>
public class MonitoringBackgroundService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(1);
    private readonly IHubContext<MonitoringHub> _hub;
    private readonly MonitoringSimulator _simulator;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MonitoringBackgroundService> _logger;

    public MonitoringBackgroundService(
        IHubContext<MonitoringHub> hub,
        MonitoringSimulator simulator,
        IServiceScopeFactory scopeFactory,
        ILogger<MonitoringBackgroundService> logger)
    {
        _hub = hub;
        _simulator = simulator;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        List<LinearRegulator> regulators;
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            regulators = await context.LinearRegulators.AsNoTracking()
                .OrderBy(r => r.Id)
                .ToListAsync(stoppingToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить список стабилизаторов для мониторинга");
            return;
        }

        if (regulators.Count == 0)
        {
            return;
        }

        _logger.LogInformation("Мониторинг запущен: {Count} стабилизаторов, интервал {Interval}",
            regulators.Count, Interval);

        using var timer = new PeriodicTimer(Interval);
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                foreach (var regulator in regulators)
                {
                    var reading = _simulator.Next(regulator);
                    await _hub.Clients
                        .Group(MonitoringHub.GroupFor(regulator.RegulatorName))
                        .SendAsync("ReceiveReading", reading, stoppingToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // штатное завершение
        }
    }
}
