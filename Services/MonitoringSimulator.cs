using VoltageRegulatorApp.Models;

namespace VoltageRegulatorApp.Services;

/// <summary>
/// Имитатор датчиков линейного стабилизатора: на каждом такте выдаёт
/// правдоподобные значения Uвх/Uвых/тока/температуры и оценивает их относительно нормы.
/// </summary>
public class MonitoringSimulator
{
    private readonly Random _rng = new();
    private const double NormalBandPercent = 2.0; // допустимое отклонение Uвых от номинала
    private const double MaxTemperature = 80.0;

    public TelemetryReading Next(LinearRegulator regulator)
    {
        double nominal = (double)regulator.OutputVoltage;
        double maxCurrent = Math.Max((double)regulator.MaxOutputCurrent, 0.01);
        double dropout = (double)regulator.DropoutVoltage;

        double inputVoltage = nominal + dropout + 1.5 + _rng.NextDouble() * 2.5;
        double loadCurrent = Math.Round(_rng.NextDouble() * maxCurrent, 3);

        double ripple = (_rng.NextDouble() - 0.5) * 0.02 * nominal;
        double sag = _rng.NextDouble() < 0.07 ? -0.06 * nominal : 0.0;
        double outputVoltage = nominal + ripple + sag;

        double temperature = 25 + loadCurrent / maxCurrent * 45 + _rng.NextDouble() * 6;

        double deviation = Math.Abs(outputVoltage - nominal) / nominal;
        bool inBand = deviation <= NormalBandPercent / 100.0;
        bool hasHeadroom = inputVoltage >= outputVoltage + dropout;
        bool overCurrent = loadCurrent > maxCurrent;
        bool overTemperature = temperature > MaxTemperature;

        bool normal = inBand && hasHeadroom && !overCurrent && !overTemperature;
        string status = normal ? "Normal" : "Warning";

        string message;
        if (normal)
        {
            message = $"В норме: отклонение Uвых {deviation * 100:F1}%";
        }
        else if (!inBand)
        {
            message = $"Отклонение Uвых {deviation * 100:F1}% (норма ≤ {NormalBandPercent:F0}%)";
        }
        else if (!hasHeadroom)
        {
            message = "Недостаточное входное напряжение (просадка)";
        }
        else if (overCurrent)
        {
            message = $"Перегрузка по току: {loadCurrent:F2} А > {maxCurrent:F2} А";
        }
        else
        {
            message = $"Перегрев: {temperature:F0} °C (норма ≤ {MaxTemperature:F0} °C)";
        }

        return new TelemetryReading
        {
            RegulatorName = regulator.RegulatorName,
            NominalOutputVoltage = regulator.OutputVoltage,
            MaxOutputCurrent = regulator.MaxOutputCurrent,
            InputVoltage = Math.Round((decimal)inputVoltage, 2),
            OutputVoltage = Math.Round((decimal)outputVoltage, 3),
            LoadCurrent = Math.Round((decimal)loadCurrent, 3),
            Temperature = Math.Round((decimal)temperature, 1),
            Status = status,
            Message = message,
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };
    }
}
