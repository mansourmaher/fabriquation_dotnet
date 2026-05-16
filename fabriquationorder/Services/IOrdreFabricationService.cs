using FabricationDotNet.Models;

namespace FabricationDotNet.Services;

public interface IOrdreFabricationService
{
    Task<IEnumerable<OrdreFabrication>> GetAllAsync();
    Task<OrdreFabrication?> GetByIdAsync(int id);
    Task AddAsync(OrdreFabrication ordre);
    Task UpdateAsync(OrdreFabrication ordre);
    Task DeleteAsync(int id);
}