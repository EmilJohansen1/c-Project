using DevHouseDomain.Entities;

namespace DevHouseDomain.Interfaces.InterfaceRepositories;

public interface IDevelopersRepository
{
    Task<IEnumerable<Developer>> GetAllDevelopersAsync();
    Task<Developer?> GetDeveloperByIdAsync(Guid id);
    Task<bool> AddDeveloperAsync(Developer developerToAdd);
    Task<bool> UpdateDeveloperAsync(Developer developerToUpdate);
    Task<bool> DeleteDeveloperAsync(Guid id);
}