using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltageRegulatorApp.Data;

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
        var regulators = await _context.LinearRegulators.ToListAsync();

        var chartData = regulators.Select(r => new
        {
            r.RegulatorName,
            r.OutputVoltage,
            r.MaxOutputCurrent,
            r.DropoutVoltage,
            r.InputVoltageMin,
            r.InputVoltageMax,
            Efficiency = r.Efficiency
        });

        return Json(chartData);
    }
}