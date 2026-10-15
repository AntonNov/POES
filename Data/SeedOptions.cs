namespace VoltageRegulatorApp.Data;

public class SeedOptions
{
    public const string SectionName = "SeedData";

    public string? AdminEmail { get; set; }
    public string? AdminPassword { get; set; }

    public string? UserEmail { get; set; }
    public string? UserPassword { get; set; }
}
