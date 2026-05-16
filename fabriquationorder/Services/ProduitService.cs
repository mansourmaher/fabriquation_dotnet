using FabricationDotNet.Models;
using FabricationDotNet.Repositories;

namespace FabricationDotNet.Services;

public class ProduitService : IProduitService
{
    private readonly IProduitRepository _repo;
    public ProduitService(IProduitRepository repo) { _repo = repo; }

    public Task<IEnumerable<Produit>> GetAllAsync() => _repo.GetAllAsync();
    public Task<Produit?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
    public Task AddAsync(Produit p) => _repo.AddAsync(p);
    public Task UpdateAsync(Produit p) => _repo.UpdateAsync(p);
    public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
}