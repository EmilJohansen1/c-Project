using Microsoft.EntityFrameworkCore;
using DevHouseDomain.Entities;
using DevHouseDomain.Interfaces.InterfaceRepositories;


namespace DevHouseInfrastructure.Repositories;

public class TeamsRepository : ITeamsRepository
{
    private readonly DevHouseDbContext _devHouseDbContext;
    
    public TeamsRepository(DevHouseDbContext devHouseDbContext)
    {
        _devHouseDbContext = devHouseDbContext;
    }
    
    public async Task<Team?> GetTeamByNameAsync(string teamName)
    {
        return await _devHouseDbContext.Teams.FirstOrDefaultAsync(t => t.Name == teamName);
    }
}