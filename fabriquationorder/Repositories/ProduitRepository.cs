using FabricationDotNet.Data;
using FabricationDotNet.Models;
using Microsoft.EntityFrameworkCore;

namespace FabricationDotNet.Repositories;

public class ProduitRepository : IProduitRepository
{
    private readonly AppDbContext _context;
    public ProduitRepository(AppDbContext context) { _context = context; }

    public async Task<IEnumerable<Produit>> GetAllAsync() => await _context.Produits.ToListAsync();
    public async Task<Produit?> GetByIdAsync(int id) => await _context.Produits.FindAsync(id);
    public async Task AddAsync(Produit p) { _context.Produits.Add(p); await _context.SaveChangesAsync(); }
    public async Task UpdateAsync(Produit p) { _context.Produits.Update(p); await _context.SaveChangesAsync(); }
    public async Task DeleteAsync(int id) { var p = await GetByIdAsync(id); if (p != null) { _context.Produits.Remove(p); await _context.SaveChangesAsync(); } }
}