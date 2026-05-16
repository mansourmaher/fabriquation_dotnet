using FabricationDotNet.Models;
using FabricationDotNet.Services;
using Microsoft.AspNetCore.Mvc;

namespace FabricationDotNet.Controllers;

public class MachineController : Controller
{
    private readonly IMachineService _service;
    public MachineController(IMachineService service) { _service = service; }

    public async Task<IActionResult> Index()
    {
        var machines = await _service.GetAllAsync();
        return View(machines);
    }

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(Machine machine)
    {
        if (!ModelState.IsValid) return View(machine);
        await _service.AddAsync(machine);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var machine = await _service.GetByIdAsync(id);
        if (machine == null) return NotFound();
        return View(machine);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Machine machine)
    {
        if (!ModelState.IsValid) return View(machine);
        await _service.UpdateAsync(machine);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}