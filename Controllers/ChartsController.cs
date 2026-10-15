using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltageRegulatorApp.Data;
using VoltageRegulatorApp.Models.ViewModels;

namespace VoltageRegulatorApp.Controllers;

public class ChartsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ChartsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "Admin,User")]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> GetChartData()
    {
        var regulators = await _context.LinearRegulators.AsNoTracking().ToListAsync();

        var chartData = regulators.Select(r => new RegulatorChartData
        {
            RegulatorName = r.RegulatorName,
            OutputVoltage = r.OutputVoltage,
            MaxOutputCurrent = r.MaxOutputCurrent,
            DropoutVoltage = r.DropoutVoltage,
            InputVoltageMin = r.InputVoltageMin,
            InputVoltageMax = r.InputVoltageMax,
            Efficiency = r.Efficiency
        });

        return Json(chartData);
    }
}