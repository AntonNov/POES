namespace VoltageRegulatorApp.Models;

public class TelemetryReading
{
    public string RegulatorName { get; init; } = string.Empty;
    public decimal NominalOutputVoltage { get; init; }
    public decimal MaxOutputCurrent { get; init; }
    public decimal InputVoltage { get; init; }
    public decimal OutputVoltage { get; init; }
    public decimal LoadCurrent { get; init; }
    public decimal Temperature { get; init; }
    public string Status { get; init; } = "Normal";
    public string Message { get; init; } = string.Empty;
    public long Timestamp { get; init; }
}
