using FabricationDotNet.Data;
using FabricationDotNet.Models;
using Microsoft.EntityFrameworkCore;

namespace FabricationDotNet.Repositories;

public class EmployeRepository : IEmployeRepository
{
    private readonly AppDbContext _context;
    public EmployeRepository(AppDbContext context) { _context = context; }

    public async Task<IEnumerable<Employe>> GetAllAsync() => await _context.Employes.Include(e => e.MachineAssignee).ToListAsync();
    public async Task<Employe?> GetByIdAsync(int id) => await _context.Employes.Include(e => e.MachineAssignee).FirstOrDefaultAsync(e => e.Id == id);
    public async Task AddAsync(Employe e) { _context.Employes.Add(e); await _context.SaveChangesAsync(); }
    public async Task UpdateAsync(Employe e) { _context.Employes.Update(e); await _context.SaveChangesAsync(); }
    public async Task DeleteAsync(int id) { var e = await _context.Employes.FindAsync(id); if (e != null) { _context.Employes.Remove(e); await _context.SaveChangesAsync(); } }
}