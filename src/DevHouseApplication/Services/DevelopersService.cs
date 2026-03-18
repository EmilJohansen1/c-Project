using DevHouseDomain.Entities;
using DevHouseDomain.Interfaces.InterfaceRepositories;
using DevHouseDomain.Interfaces.InterfaceServices;
using DevHouseDomain.Dtos;
using System.Xml.Schema;

namespace DevHouseApplication.Services;

public class DevelopersService : IDeveloperService
{
    private readonly IDevelopersRepository _developersRepository;

    public DevelopersService(IDevelopersRepository developersRepository)
    {
        _developersRepository = developersRepository;
    }

    public async Task<IEnumerable<DeveloperDto>> GetAllDevelopersAsync()
    {
        var dbDevelopers = await _developersRepository.GetAllDevelopersAsync();
        return dbDevelopers.Select(d => MapToDeveloperDto(d));
    }
    public async Task<DeveloperDto?> GetDeveloperByIdAsync(Guid developerId)
    {
        var dbDeveloper = await _developersRepository.GetDeveloperByIdAsync(developerId);
        if (dbDeveloper != null)
        {
            return MapToDeveloperDto(dbDeveloper);
        }
        return null;
    }
    
    public async Task<bool> AddDeveloperAsync(DeveloperDto developerDto)
    {
        var developerToCreate = MapToDeveloperEntity(developerDto);
        return await _developersRepository.CreateDeveloperAsync(developerToCreate);
    }
    public async Task<bool> UpdateDeveloperAsync(DeveloperDto developerDto)
    {
        var developerToUpdate = MapToDeveloperEntity(developerDto);
        return await _developersRepository.UpdateDeveloperAsync(developerToUpdate);
    }
    public async Task<bool> DeleteDeveloperAsync(Guid developerId)
    {
        return await _developersRepository.DeleteDeveloperAsync(developerId);
    }

    public DeveloperDto MapToDeveloperDto(Developer entityDeveloper)
    {
        return new DeveloperDto
        {
            Id = entityDeveloper.Id,
            FirstName = entityDeveloper.FirstName,
            LastName = entityDeveloper.LastName,
            RoleId = entityDeveloper.RoleId,
            TeamId = entityDeveloper.TeamId
        };
    }
    public Developer MapToDeveloperEntity(DeveloperDto dtoDeveloper)
    {
        return new Developer
        {
            Id = dtoDeveloper.Id != Guid.Empty ? dtoDeveloper.Id : Guid.NewGuid(),
            FirstName = dtoDeveloper.FirstName,
            LastName = dtoDeveloper.LastName,
            RoleId = dtoDeveloper.RoleId,
            TeamId = dtoDeveloper.TeamId
        };
    }
}