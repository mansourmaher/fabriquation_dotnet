using FabricationDotNet.Models;

namespace FabricationDotNet.Repositories;

public interface IEmployeRepository
{
    Task<IEnumerable<Employe>> GetAllAsync();
    Task<Employe?> GetByIdAsync(int id);
    Task AddAsync(Employe employe);
    Task UpdateAsync(Employe employe);
    Task DeleteAsync(int id);
}