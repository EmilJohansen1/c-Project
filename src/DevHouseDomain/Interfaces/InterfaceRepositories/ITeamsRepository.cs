using DevHouseDomain.Entities;

namespace DevHouseDomain.Interfaces.InterfaceRepositories;

public interface ITeamsRepository
{
    Task<IEnumerable<Team>> GetAllTeamsAsync();
    Task<Team?> GetTeamByIdAsync(Guid id);
    Task<Team?> GetTeamByNameAsync(string teamName);
    Task<bool> AddTeamAsync(Team teamToAdd);
    Task<bool> UpdateTeamAsync(Team teamToUpdate);
    Task<bool> DeleteTeamAsync(Guid id);
}