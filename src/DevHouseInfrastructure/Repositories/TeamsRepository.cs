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

    public async Task<IEnumerable<Team>> GetAllTeamsAsync()
    {
        return await _devHouseDbContext.Teams.ToListAsync();
    }

    public async Task<Team?> GetTeamByIdAsync(Guid id)
    {
        return await _devHouseDbContext.Teams.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<bool> AddTeamAsync(Team teamToAdd)
    {
        await _devHouseDbContext.Teams.AddAsync(teamToAdd);
        await _devHouseDbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateTeamAsync(Team teamToUpdate)
    {
        var existingTeam = await _devHouseDbContext.Teams.FindAsync(teamToUpdate.Id);
        if (existingTeam == null) return false;

        _devHouseDbContext.Entry(existingTeam).CurrentValues.SetValues(teamToUpdate);
        await _devHouseDbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTeamAsync(Guid id)
    {
        var team = await _devHouseDbContext.Teams.FindAsync(id);
        if (team == null) return false;

        _devHouseDbContext.Teams.Remove(team);
        await _devHouseDbContext.SaveChangesAsync();
        return true;
    }

}