using FabricationDotNet.Models;
using FabricationDotNet.Services;
using Microsoft.AspNetCore.Mvc;

namespace FabricationDotNet.Controllers;

public class ProduitController : Controller
{
    private readonly IProduitService _service;
    public ProduitController(IProduitService service) { _service = service; }

    public async Task<IActionResult> Index()
    {
        var produits = await _service.GetAllAsync();
        return View(produits);
    }

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(Produit produit)
    {
        if (!ModelState.IsValid) return View(produit);
        await _service.AddAsync(produit);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var produit = await _service.GetByIdAsync(id);
        if (produit == null) return NotFound();
        return View(produit);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Produit produit)
    {
        if (!ModelState.IsValid) return View(produit);
        await _service.UpdateAsync(produit);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}