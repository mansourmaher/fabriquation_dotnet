using FabricationDotNet.Models;
using FabricationDotNet.Repositories;

namespace FabricationDotNet.Services;

public class EmployeService : IEmployeService
{
    private readonly IEmployeRepository _repo;
    public EmployeService(IEmployeRepository repo) { _repo = repo; }

    public Task<IEnumerable<Employe>> GetAllAsync() => _repo.GetAllAsync();
    public Task<Employe?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
    public Task AddAsync(Employe e) => _repo.AddAsync(e);
    public Task UpdateAsync(Employe e) => _repo.UpdateAsync(e);
    public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
}