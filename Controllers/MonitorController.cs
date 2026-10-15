using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltageRegulatorApp.Data;

namespace VoltageRegulatorApp.Controllers;

[Authorize(Roles = "Admin,User")]
public class MonitorController : Controller
{
    private readonly ApplicationDbContext _context;

    public MonitorController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var regulators = await _context.LinearRegulators.AsNoTracking()
            .OrderBy(r => r.RegulatorName)
            .ToListAsync();

        return View(regulators);
    }
}
