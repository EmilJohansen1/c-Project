using DevHouseDomain.Dtos;
using DevHouseDomain.Entities;

namespace DevHouseDomain.Interfaces.InterfaceServices;

public interface IDeveloperService
{
    Task<IEnumerable<DeveloperDto>> GetAllDevelopersAsync();
    Task<DeveloperDto?> GetDeveloperByIdAsync(Guid developerId);
    Task<bool> AddDeveloperAsync(DeveloperDto developerDto);
    Task<bool> UpdateDeveloperAsync(DeveloperDto developerDto);
    Task<bool> DeleteDeveloperAsync(Guid developerId);
    DeveloperDto MapToDeveloperDto(Developer entityDeveloper);
    Developer MapToDeveloperEntity(DeveloperDto entityDeveloper);
}