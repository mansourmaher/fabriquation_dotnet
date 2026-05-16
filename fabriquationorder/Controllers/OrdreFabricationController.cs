using FabricationDotNet.Models;
using FabricationDotNet.Services;
using Microsoft.AspNetCore.Mvc;

namespace FabricationDotNet.Controllers;

public class OrdreFabricationController : Controller
{
    private readonly IOrdreFabricationService _service;
    private readonly IProduitService _produitService;
    public OrdreFabricationController(IOrdreFabricationService service, IProduitService produitService)
    {
        _service = service;
        _produitService = produitService;
    }

    public async Task<IActionResult> Index()
    {
        var ordres = await _service.GetAllAsync();
        return View(ordres);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Produits = await _produitService.GetAllAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(OrdreFabrication ordre)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Produits = await _produitService.GetAllAsync();
            return View(ordre);
        }
        await _service.AddAsync(ordre);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ordre = await _service.GetByIdAsync(id);
        if (ordre == null) return NotFound();
        ViewBag.Produits = await _produitService.GetAllAsync();
        return View(ordre);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(OrdreFabrication ordre)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Produits = await _produitService.GetAllAsync();
            return View(ordre);
        }
        await _service.UpdateAsync(ordre);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}