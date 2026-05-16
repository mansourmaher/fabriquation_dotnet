using FabricationDotNet.Models;
using FabricationDotNet.Services;
using Microsoft.AspNetCore.Mvc;

namespace FabricationDotNet.Controllers;

public class EmployeController : Controller
{
    private readonly IEmployeService _service;
    private readonly IMachineService _machineService;
    public EmployeController(IEmployeService service, IMachineService machineService)
    {
        _service = service;
        _machineService = machineService;
    }

    public async Task<IActionResult> Index()
    {
        var employes = await _service.GetAllAsync();
        return View(employes);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Machines = await _machineService.GetAllAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Employe employe)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Machines = await _machineService.GetAllAsync();
            return View(employe);
        }
        await _service.AddAsync(employe);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var employe = await _service.GetByIdAsync(id);
        if (employe == null) return NotFound();
        ViewBag.Machines = await _machineService.GetAllAsync();
        return View(employe);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Employe employe)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Machines = await _machineService.GetAllAsync();
            return View(employe);
        }
        await _service.UpdateAsync(employe);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}