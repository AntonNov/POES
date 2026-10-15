namespace VoltageRegulatorApp.Models.ViewModels;

public class RegulatorChartData
{
    public string RegulatorName { get; init; } = string.Empty;
    public decimal OutputVoltage { get; init; }
    public decimal MaxOutputCurrent { get; init; }
    public decimal DropoutVoltage { get; init; }
    public decimal InputVoltageMin { get; init; }
    public decimal InputVoltageMax { get; init; }
    public decimal Efficiency { get; init; }
}
