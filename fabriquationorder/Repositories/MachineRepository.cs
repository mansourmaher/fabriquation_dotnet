using FabricationDotNet.Data;
using FabricationDotNet.Models;
using Microsoft.EntityFrameworkCore;

namespace FabricationDotNet.Repositories;

public class MachineRepository : IMachineRepository
{
    private readonly AppDbContext _context;
    public MachineRepository(AppDbContext context) { _context = context; }

    public async Task<IEnumerable<Machine>> GetAllAsync() => await _context.Machines.ToListAsync();
    public async Task<Machine?> GetByIdAsync(int id) => await _context.Machines.FindAsync(id);
    public async Task AddAsync(Machine m) { _context.Machines.Add(m); await _context.SaveChangesAsync(); }
    public async Task UpdateAsync(Machine m) { _context.Machines.Update(m); await _context.SaveChangesAsync(); }
    public async Task DeleteAsync(int id) { var m = await GetByIdAsync(id); if (m != null) { _context.Machines.Remove(m); await _context.SaveChangesAsync(); } }
}