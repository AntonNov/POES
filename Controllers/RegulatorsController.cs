using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltageRegulatorApp.Data;
using VoltageRegulatorApp.Models;
using VoltageRegulatorApp.Models.ViewModels;

namespace VoltageRegulatorApp.Controllers;

public class RegulatorsController : Controller
{
    private readonly ApplicationDbContext _context;

    public RegulatorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> Index(string sortOrder, string searchString, int page = 1)
    {
        ViewData["CurrentSort"] = sortOrder;
        ViewData["CurrentFilter"] = searchString;
        ViewData["NameSort"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        ViewData["OutputVoltageSort"] = sortOrder == "OutputVoltage" ? "OutputVoltage_desc" : "OutputVoltage";
        ViewData["MaxCurrentSort"] = sortOrder == "MaxCurrent" ? "MaxCurrent_desc" : "MaxCurrent";
        ViewData["DropoutVoltageSort"] = sortOrder == "DropoutVoltage" ? "DropoutVoltage_desc" : "DropoutVoltage";
        ViewData["InputVoltageMinSort"] = sortOrder == "InputVoltageMin" ? "InputVoltageMin_desc" : "InputVoltageMin";
        ViewData["InputVoltageMaxSort"] = sortOrder == "InputVoltageMax" ? "InputVoltageMax_desc" : "InputVoltageMax";
        ViewData["EfficiencySort"] = sortOrder == "Efficiency" ? "Efficiency_desc" : "Efficiency";

        var regulators = from s in _context.LinearRegulators
                         select s;

        // SQLite не поддерживает сортировку по DECIMAL (хранит как TEXT),
        // поэтому загружаем данные и фильтруем/сортируем в памяти.
        var list = await regulators.ToListAsync();

        if (!string.IsNullOrEmpty(searchString))
        {
            list = list.Where(s => s.RegulatorName.Contains(searchString, StringComparison.OrdinalIgnoreCase)).ToList();
        }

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

        int pageSize = 10;
        int totalItems = sorted.Count();
        int totalPages = totalItems == 0 ? 1 : (int)Math.Ceiling(totalItems / (double)pageSize);
        page = Math.Clamp(page, 1, totalPages);
        var items = sorted.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        ViewBag.TotalPages = totalPages;
        ViewBag.CurrentPage = page;

        return View(items);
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
            TempData["SuccessMessage"] = "Стабилизатор успешно добавлен!";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> Details(int? id)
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

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var regulator = await _context.LinearRegulators.FindAsync(id);
        if (regulator == null) return NotFound();

        var viewModel = new RegulatorCreateViewModel
        {
            RegulatorName = regulator.RegulatorName,
            OutputVoltage = regulator.OutputVoltage,
            MaxOutputCurrent = regulator.MaxOutputCurrent,
            DropoutVoltage = regulator.DropoutVoltage,
            InputVoltageMin = regulator.InputVoltageMin,
            InputVoltageMax = regulator.InputVoltageMax
        };

        ViewBag.Id = regulator.Id;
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

            _context.Update(regulator);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Стабилизатор успешно обновлён!";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Id = id;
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
            TempData["SuccessMessage"] = "Стабилизатор успешно удалён!";
        }
        return RedirectToAction(nameof(Index));
    }
}
