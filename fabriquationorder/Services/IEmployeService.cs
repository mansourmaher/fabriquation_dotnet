using FabricationDotNet.Models;

namespace FabricationDotNet.Services;

public interface IEmployeService
{
    Task<IEnumerable<Employe>> GetAllAsync();
    Task<Employe?> GetByIdAsync(int id);
    Task AddAsync(Employe employe);
    Task UpdateAsync(Employe employe);
    Task DeleteAsync(int id);
}