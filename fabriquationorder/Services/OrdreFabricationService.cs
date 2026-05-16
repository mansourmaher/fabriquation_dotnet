using FabricationDotNet.Models;
using FabricationDotNet.Repositories;

namespace FabricationDotNet.Services;

public class OrdreFabricationService : IOrdreFabricationService
{
    private readonly IOrdreFabricationRepository _repo;
    public OrdreFabricationService(IOrdreFabricationRepository repo) { _repo = repo; }

    public Task<IEnumerable<OrdreFabrication>> GetAllAsync() => _repo.GetAllAsync();
    public Task<OrdreFabrication?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
    public Task AddAsync(OrdreFabrication o) => _repo.AddAsync(o);
    public Task UpdateAsync(OrdreFabrication o) => _repo.UpdateAsync(o);
    public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
}