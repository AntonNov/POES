using VoltageRegulatorApp.Models;

namespace VoltageRegulatorApp.Models.ViewModels;

public class RegulatorIndexViewModel
{
    public IReadOnlyList<LinearRegulator> Regulators { get; init; } = Array.Empty<LinearRegulator>();

    public int CurrentPage { get; init; }
    public int TotalPages { get; init; }
    public string? CurrentSort { get; init; }
    public string? CurrentFilter { get; init; }

    public string NameSort { get; init; } = string.Empty;
    public string OutputVoltageSort { get; init; } = string.Empty;
    public string MaxCurrentSort { get; init; } = string.Empty;
    public string DropoutVoltageSort { get; init; } = string.Empty;
    public string InputVoltageMinSort { get; init; } = string.Empty;
    public string InputVoltageMaxSort { get; init; } = string.Empty;
    public string EfficiencySort { get; init; } = string.Empty;
}
