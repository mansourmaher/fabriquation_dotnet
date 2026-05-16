using FabricationDotNet.Data;
using FabricationDotNet.Models;
using Microsoft.EntityFrameworkCore;

namespace FabricationDotNet.Repositories;

public class OrdreFabricationRepository : IOrdreFabricationRepository
{
    private readonly AppDbContext _context;
    public OrdreFabricationRepository(AppDbContext context) { _context = context; }

    public async Task<IEnumerable<OrdreFabrication>> GetAllAsync() => await _context.OrdresFabrication.Include(o => o.Produit).ToListAsync();
    public async Task<OrdreFabrication?> GetByIdAsync(int id) => await _context.OrdresFabrication.Include(o => o.Produit).FirstOrDefaultAsync(o => o.Id == id);
    public async Task AddAsync(OrdreFabrication o) { _context.OrdresFabrication.Add(o); await _context.SaveChangesAsync(); }
    public async Task UpdateAsync(OrdreFabrication o) { _context.OrdresFabrication.Update(o); await _context.SaveChangesAsync(); }
    public async Task DeleteAsync(int id) { var o = await _context.OrdresFabrication.FindAsync(id); if (o != null) { _context.OrdresFabrication.Remove(o); await _context.SaveChangesAsync(); } }
}