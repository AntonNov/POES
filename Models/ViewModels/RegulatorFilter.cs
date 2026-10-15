namespace VoltageRegulatorApp.Models.ViewModels;

public class RegulatorFilter
{
    public string? SearchString { get; set; }
    public string? SortOrder { get; set; }

    public decimal? OutputVoltageMin { get; set; }
    public decimal? OutputVoltageMax { get; set; }

    public decimal? MaxCurrentMin { get; set; }
    public decimal? MaxCurrentMax { get; set; }

    public decimal? DropoutMin { get; set; }
    public decimal? DropoutMax { get; set; }

    public decimal? InputVoltageMin { get; set; }
    public decimal? InputVoltageMax { get; set; }

    public bool HasActiveFilters =>
        !string.IsNullOrWhiteSpace(SearchString) ||
        OutputVoltageMin is not null || OutputVoltageMax is not null ||
        MaxCurrentMin is not null || MaxCurrentMax is not null ||
        DropoutMin is not null || DropoutMax is not null ||
        InputVoltageMin is not null || InputVoltageMax is not null;
}
