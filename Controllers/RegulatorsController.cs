using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using VoltageRegulatorApp.Data;
using VoltageRegulatorApp.Hubs;
using VoltageRegulatorApp.Models;
using VoltageRegulatorApp.Models.ViewModels;
using VoltageRegulatorApp.Services;

namespace VoltageRegulatorApp.Controllers;

public class RegulatorsController : Controller
{
    private const string RegulatorsChangedEvent = "RegulatorsChanged";

    private readonly ApplicationDbContext _context;
    private readonly IRegulatorExporter _exporter;
    private readonly IHubContext<RegulatorsHub> _hubContext;
    private readonly ILogger<RegulatorsController> _logger;

    public RegulatorsController(
        ApplicationDbContext context,
        IRegulatorExporter exporter,
        IHubContext<RegulatorsHub> hubContext,
        ILogger<RegulatorsController> logger)
    {
        _context = context;
        _exporter = exporter;
        _hubContext = hubContext;
        _logger = logger;
    }

    private bool IsLivePartialRequest =>
        string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);

    private IActionResult LivePartial(string viewName, object model)
    {
        Response.Headers["X-Live-Partial"] = "1";
        return PartialView(viewName, model);
    }

    private async Task NotifyChangedAsync(string action, int id)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync(RegulatorsChangedEvent, new { action, id });
        }
        catch (Exception ex)
        {
            // Справочник уже сохранён — сбой оповещения не должен ломать ответ пользователю.
            _logger.LogWarning(ex, "Не удалось разослать событие об изменении стабилизатора {Id}", id);
        }
    }

    private const int PageSize = 10;

    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> Index([FromQuery] RegulatorFilter filter, int page = 1)
    {
        // SQLite не поддерживает сортировку по DECIMAL (хранит как TEXT),
        // поэтому загружаем данные и фильтруем/сортируем в памяти.
        var list = await _context.LinearRegulators.AsNoTracking().ToListAsync();

        list = ApplyFilter(list, filter);
        var sorted = Sort(list, filter.SortOrder);
        var sortOrder = filter.SortOrder;

        int totalItems = sorted.Count();
        int totalPages = totalItems == 0 ? 1 : (int)Math.Ceiling(totalItems / (double)PageSize);
        page = Math.Clamp(page, 1, totalPages);

        var model = new RegulatorIndexViewModel
        {
            Regulators = sorted.Skip((page - 1) * PageSize).Take(PageSize).ToList(),
            Filter = filter,
            CurrentPage = page,
            TotalPages = totalPages,
            NameSort = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "",
            OutputVoltageSort = sortOrder == "OutputVoltage" ? "OutputVoltage_desc" : "OutputVoltage",
            MaxCurrentSort = sortOrder == "MaxCurrent" ? "MaxCurrent_desc" : "MaxCurrent",
            DropoutVoltageSort = sortOrder == "DropoutVoltage" ? "DropoutVoltage_desc" : "DropoutVoltage",
            InputVoltageMinSort = sortOrder == "InputVoltageMin" ? "InputVoltageMin_desc" : "InputVoltageMin",
            InputVoltageMaxSort = sortOrder == "InputVoltageMax" ? "InputVoltageMax_desc" : "InputVoltageMax",
            EfficiencySort = sortOrder == "Efficiency" ? "Efficiency_desc" : "Efficiency"
        };

        if (IsLivePartialRequest)
        {
            return LivePartial("_IndexResults", model);
        }

        return View(model);
    }

    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> ExportCsv([FromQuery] RegulatorFilter filter)
    {
        var list = Sort(ApplyFilter(await _context.LinearRegulators.AsNoTracking().ToListAsync(), filter), filter.SortOrder);
        var bytes = _exporter.ToCsv(list);
        return File(bytes, "text/csv; charset=utf-8", $"regulators_{DateTime.Now:yyyyMMdd_HHmm}.csv");
    }

    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> ExportExcel([FromQuery] RegulatorFilter filter)
    {
        var list = Sort(ApplyFilter(await _context.LinearRegulators.AsNoTracking().ToListAsync(), filter), filter.SortOrder);
        var bytes = _exporter.ToExcel(list);
        return File(bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"regulators_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    private static List<LinearRegulator> ApplyFilter(List<LinearRegulator> list, RegulatorFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.SearchString))
        {
            list = list.Where(s => s.RegulatorName.Contains(filter.SearchString, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (filter.OutputVoltageMin is { } ovMin) list = list.Where(s => s.OutputVoltage >= ovMin).ToList();
        if (filter.OutputVoltageMax is { } ovMax) list = list.Where(s => s.OutputVoltage <= ovMax).ToList();

        if (filter.MaxCurrentMin is { } icMin) list = list.Where(s => s.MaxOutputCurrent >= icMin).ToList();
        if (filter.MaxCurrentMax is { } icMax) list = list.Where(s => s.MaxOutputCurrent <= icMax).ToList();

        if (filter.DropoutMin is { } dMin) list = list.Where(s => s.DropoutVoltage >= dMin).ToList();
        if (filter.DropoutMax is { } dMax) list = list.Where(s => s.DropoutVoltage <= dMax).ToList();

        if (filter.InputVoltageMin is { } inMin) list = list.Where(s => s.InputVoltageMin >= inMin).ToList();
        if (filter.InputVoltageMax is { } inMax) list = list.Where(s => s.InputVoltageMax <= inMax).ToList();

        return list;
    }

    private static List<LinearRegulator> Sort(List<LinearRegulator> list, string? sortOrder)
    {
        IEnumerable<LinearRegulator> sorted = sortOrder switch
        {
            "name_desc" => list.OrderByDescending(s => s.RegulatorName),
            "OutputVoltage" => list.OrderBy(s => s.OutputVoltage),
            "OutputVoltage_desc" => list.OrderByDescending(s => s.OutputVoltage),
            "MaxCurrent" => list.OrderBy(s => s.MaxOutputCurrent),
            "MaxCurrent_desc" => list.OrderByDescending(s => s.MaxOutputCurrent),
            "DropoutVoltage" => list.OrderBy(s => s.DropoutVoltage),
            "DropoutVoltage_desc" => list.OrderByDescending(s => s.DropoutVoltage),
            "InputVoltageMin" => list.OrderBy(s => s.InputVoltageMin),
            "InputVoltageMin_desc" => list.OrderByDescending(s => s.InputVoltageMin),
            "InputVoltageMax" => list.OrderBy(s => s.InputVoltageMax),
            "InputVoltageMax_desc" => list.OrderByDescending(s => s.InputVoltageMax),
            "Efficiency" => list.OrderBy(s => s.Efficiency),
            "Efficiency_desc" => list.OrderByDescending(s => s.Efficiency),
            _ => list.OrderBy(s => s.RegulatorName)
        };

        return sorted.ToList();
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(RegulatorCreateViewModel model)
    {
        if (ModelState.IsValid)
        {
            var regulator = new LinearRegulator
            {
                RegulatorName = model.RegulatorName,
                OutputVoltage = model.OutputVoltage,
                MaxOutputCurrent = model.MaxOutputCurrent,
                DropoutVoltage = model.DropoutVoltage,
                InputVoltageMin = model.InputVoltageMin,
                InputVoltageMax = model.InputVoltageMax
            };

            _context.LinearRegulators.Add(regulator);
            await _context.SaveChangesAsync();
            await NotifyChangedAsync("created", regulator.Id);
            TempData["SuccessMessage"] = "Стабилизатор успешно добавлен!";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var regulator = await _context.LinearRegulators.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
        if (regulator == null) return NotFound();

        var viewModel = new RegulatorDetailsViewModel
        {
            Id = regulator.Id,
            RegulatorName = regulator.RegulatorName,
            OutputVoltage = regulator.OutputVoltage,
            MaxOutputCurrent = regulator.MaxOutputCurrent,
            DropoutVoltage = regulator.DropoutVoltage,
            InputVoltageMin = regulator.InputVoltageMin,
            InputVoltageMax = regulator.InputVoltageMax,
            Efficiency = regulator.Efficiency
        };

        if (IsLivePartialRequest)
        {
            return LivePartial("_DetailsCard", viewModel);
        }

        return View(viewModel);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var regulator = await _context.LinearRegulators.FindAsync(id);
        if (regulator == null) return NotFound();

        var viewModel = new RegulatorCreateViewModel
        {
            Id = regulator.Id,
            RegulatorName = regulator.RegulatorName,
            OutputVoltage = regulator.OutputVoltage,
            MaxOutputCurrent = regulator.MaxOutputCurrent,
            DropoutVoltage = regulator.DropoutVoltage,
            InputVoltageMin = regulator.InputVoltageMin,
            InputVoltageMax = regulator.InputVoltageMax
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, RegulatorCreateViewModel model)
    {
        if (id <= 0) return NotFound();

        if (ModelState.IsValid)
        {
            var regulator = await _context.LinearRegulators.FindAsync(id);
            if (regulator == null) return NotFound();

            regulator.RegulatorName = model.RegulatorName;
            regulator.OutputVoltage = model.OutputVoltage;
            regulator.MaxOutputCurrent = model.MaxOutputCurrent;
            regulator.DropoutVoltage = model.DropoutVoltage;
            regulator.InputVoltageMin = model.InputVoltageMin;
            regulator.InputVoltageMax = model.InputVoltageMax;

            await _context.SaveChangesAsync();
            await NotifyChangedAsync("updated", regulator.Id);
            TempData["SuccessMessage"] = "Стабилизатор успешно обновлён!";
            return RedirectToAction(nameof(Index));
        }
        model.Id = id;
        return View(model);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var regulator = await _context.LinearRegulators.FindAsync(id);
        if (regulator == null) return NotFound();

        var viewModel = new RegulatorDetailsViewModel
        {
            Id = regulator.Id,
            RegulatorName = regulator.RegulatorName,
            OutputVoltage = regulator.OutputVoltage,
            MaxOutputCurrent = regulator.MaxOutputCurrent,
            DropoutVoltage = regulator.DropoutVoltage,
            InputVoltageMin = regulator.InputVoltageMin,
            InputVoltageMax = regulator.InputVoltageMax,
            Efficiency = regulator.Efficiency
        };

        return View(viewModel);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var regulator = await _context.LinearRegulators.FindAsync(id);
        if (regulator != null)
        {
            _context.LinearRegulators.Remove(regulator);
            await _context.SaveChangesAsync();
            await NotifyChangedAsync("deleted", id);
            TempData["SuccessMessage"] = "Стабилизатор успешно удалён!";
        }
        return RedirectToAction(nameof(Index));
    }
}
