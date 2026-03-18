using DevHouseDomain.Entities;
using DevHouseDomain.Interfaces.InterfaceRepositories;
using DevHouseDomain.Interfaces.InterfaceServices;
using DevHouseDomain.Dtos;
using System.Xml.Schema;

namespace DevHouseApplication.Services;

public class TeamsService : ITeamsServices
{
    private readonly ITeamsRepository _teamsRepository;

    public TeamsService(ITeamsRepository teamsRepository)
    {
        _teamsRepository = teamsRepository;
    }

    public async Task<IEnumerable<TeamDto>> GetAllTeamsAsync()
    {
        var dbTeams = await _teamsRepository.GetAllTeamsAsync();
        return dbTeams.Select(t => MapToTeamDto(t));
    }
    public async Task<TeamDto?> GetTeamByIdAsync(Guid id)
    {
        var dbTeam = await _teamsRepository.GetTeamByIdAsync(id);
        if (dbTeam != null)
        {
            return MapToTeamDto(dbTeam);
        }
        return null;
    }
    public async Task<bool> AddTeamAsync(AddTeamDto teamDto)
    {
        var existingTeam = await _teamsRepository.GetTeamByNameAsync(teamDto.Name ?? "");        
        if (existingTeam != null)
        {
            return false;
        }

        var teamToCreate = new Team
        {
            Id = Guid.NewGuid(),
            Name = teamDto.Name
        };
        return await _teamsRepository.AddTeamAsync(teamToCreate);
        
    }
    public async Task<bool> UpdateTeamAsync(TeamDto teamDto)
    {
        var teamToUpdate = MapToTeamEntity(teamDto);
        return await _teamsRepository.UpdateTeamAsync(teamToUpdate);
    }
    public async Task<bool> DeleteTeamAsync(Guid id)
    {
        return await _teamsRepository.DeleteTeamAsync(id);
    }
    public TeamDto MapToTeamDto(Team entityTeam)
    {
        return new TeamDto
        {
            Id = entityTeam.Id,
            Name = entityTeam.Name
        };
    }
    public Team MapToTeamEntity(TeamDto dtoTeam)
    {
        return new Team
        {
            Id = dtoTeam.Id,
            Name = dtoTeam.Name
        };
    }
}

