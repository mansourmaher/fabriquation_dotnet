using FabricationDotNet.Models;
using FabricationDotNet.Repositories;

namespace FabricationDotNet.Services;

public class MachineService : IMachineService
{
    private readonly IMachineRepository _repo;
    public MachineService(IMachineRepository repo) { _repo = repo; }

    public Task<IEnumerable<Machine>> GetAllAsync() => _repo.GetAllAsync();
    public Task<Machine?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
    public Task AddAsync(Machine m) => _repo.AddAsync(m);
    public Task UpdateAsync(Machine m) => _repo.UpdateAsync(m);
    public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
}