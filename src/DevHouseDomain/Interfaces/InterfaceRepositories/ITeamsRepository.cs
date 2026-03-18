using DevHouseDomain.Entities;

namespace DevHouseDomain.Interfaces.InterfaceRepositories;

public interface ITeamsRepository
{
    Task<Team?> GetTeamByNameAsync(string teamName);
}