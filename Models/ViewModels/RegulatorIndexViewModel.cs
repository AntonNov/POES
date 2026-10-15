using System.Globalization;
using VoltageRegulatorApp.Models;

namespace VoltageRegulatorApp.Models.ViewModels;

public class RegulatorIndexViewModel
{
    public IReadOnlyList<LinearRegulator> Regulators { get; init; } = Array.Empty<LinearRegulator>();

    public RegulatorFilter Filter { get; init; } = new();
    public int CurrentPage { get; init; }
    public int TotalPages { get; init; }

    public string NameSort { get; init; } = string.Empty;
    public string OutputVoltageSort { get; init; } = string.Empty;
    public string MaxCurrentSort { get; init; } = string.Empty;
    public string DropoutVoltageSort { get; init; } = string.Empty;
    public string InputVoltageMinSort { get; init; } = string.Empty;
    public string InputVoltageMaxSort { get; init; } = string.Empty;
    public string EfficiencySort { get; init; } = string.Empty;

    /// <summary>Текущие фильтры/сортировка в виде route-значений (для ссылок экспорта, сортировки, пагинации).</summary>
    public Dictionary<string, string> BuildRouteValues(string? sortOrder, int? page = null)
    {
        var values = new Dictionary<string, string>();

        void Add(string key, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                values[key] = value!;
            }
        }

        string? Dec(decimal? value) => value?.ToString(CultureInfo.InvariantCulture);

        Add("searchString", Filter.SearchString);
        Add("outputVoltageMin", Dec(Filter.OutputVoltageMin));
        Add("outputVoltageMax", Dec(Filter.OutputVoltageMax));
        Add("maxCurrentMin", Dec(Filter.MaxCurrentMin));
        Add("maxCurrentMax", Dec(Filter.MaxCurrentMax));
        Add("dropoutMin", Dec(Filter.DropoutMin));
        Add("dropoutMax", Dec(Filter.DropoutMax));
        Add("inputVoltageMin", Dec(Filter.InputVoltageMin));
        Add("inputVoltageMax", Dec(Filter.InputVoltageMax));
        Add("sortOrder", sortOrder);

        if (page is > 1)
        {
            Add("page", page.Value.ToString());
        }

        return values;
    }
}
