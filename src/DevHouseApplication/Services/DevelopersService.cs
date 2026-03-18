using DevHouseDomain.Entities;
using DevHouseDomain.Interfaces.InterfaceRepositories;
using DevHouseDomain.Interfaces.InterfaceServices;
using DevHouseDomain.Dtos;
using System.Xml.Schema;

namespace DevHouseApplication.Services;

public class DevelopersService : IDeveloperService
{
    private readonly IDevelopersRepository _developersRepository;
    private readonly ITeamsRepository _teamsRepository;
    private readonly IRolesRepository _rolesRepository;

    public DevelopersService(IDevelopersRepository developersRepository, ITeamsRepository teamsRepository, IRolesRepository rolesRepository)
    {
        _developersRepository = developersRepository;
        _teamsRepository = teamsRepository;
        _rolesRepository = rolesRepository;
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
    
    public async Task<bool> AddDeveloperAsync(AddDeveloperDto developerDto)
    {
        var role = await _rolesRepository.GetRoleByNameAsync(developerDto.RoleName ?? string.Empty);
        var team = await _teamsRepository.GetTeamByNameAsync(developerDto.TeamName ?? string.Empty);

        if (role == null || team == null)
        {
            return false;
        }

        var developerToCreate = new Developer
        {
            Id = Guid.NewGuid(),
            FirstName = developerDto.FirstName,
            LastName = developerDto.LastName,
            RoleId = role.Id,
            TeamId = team.Id
        };
        return await _developersRepository.AddDeveloperAsync(developerToCreate);
    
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
            Id = dtoDeveloper.Id,
            FirstName = dtoDeveloper.FirstName,
            LastName = dtoDeveloper.LastName,
            RoleId = dtoDeveloper.RoleId,
            TeamId = dtoDeveloper.TeamId
        };
    }
}