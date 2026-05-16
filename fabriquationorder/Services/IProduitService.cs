using FabricationDotNet.Models;

namespace FabricationDotNet.Services;

public interface IProduitService
{
    Task<IEnumerable<Produit>> GetAllAsync();
    Task<Produit?> GetByIdAsync(int id);
    Task AddAsync(Produit produit);
    Task UpdateAsync(Produit produit);
    Task DeleteAsync(int id);
}