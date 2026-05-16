using FabricationDotNet.Models;

namespace FabricationDotNet.Services;

public interface IMachineService
{
    Task<IEnumerable<Machine>> GetAllAsync();
    Task<Machine?> GetByIdAsync(int id);
    Task AddAsync(Machine machine);
    Task UpdateAsync(Machine machine);
    Task DeleteAsync(int id);
}