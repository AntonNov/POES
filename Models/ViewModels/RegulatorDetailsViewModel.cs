namespace VoltageRegulatorApp.Models.ViewModels;

public class RegulatorDetailsViewModel
{
    public int Id { get; set; }
    public string RegulatorName { get; set; } = string.Empty;
    public decimal OutputVoltage { get; set; }
    public decimal MaxOutputCurrent { get; set; }
    public decimal DropoutVoltage { get; set; }
    public decimal InputVoltageMin { get; set; }
    public decimal InputVoltageMax { get; set; }
    public decimal Efficiency { get; set; }
}
