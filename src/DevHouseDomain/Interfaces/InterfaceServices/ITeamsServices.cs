using DevHouseDomain.Entities;
using DevHouseDomain.Dtos;

namespace DevHouseDomain.Interfaces.InterfaceServices;

public interface ITeamsServices
{
    Task<IEnumerable<TeamDto>> GetAllTeamsAsync();
    Task<TeamDto?> GetTeamByIdAsync(Guid id);
    Task<bool> AddTeamAsync(AddTeamDto teamDto);
    Task<bool> UpdateTeamAsync(TeamDto teamDto);
    Task<bool> DeleteTeamAsync(Guid id);
    TeamDto MapToTeamDto(Team entityTeam);
    Team MapToTeamEntity(TeamDto dtoTeam);

}