using Microsoft.EntityFrameworkCore;
using DevHouseDomain.Entities;
using DevHouseDomain.Interfaces.InterfaceRepositories;


namespace DevHouseInfrastructure.Repositories;

public class DeveloperRepository : IDevelopersRepository
{
    private readonly DevHouseDbContext _devHouseDbContext;
    
    public DeveloperRepository(DevHouseDbContext devHouseDbContext)
    {
        _devHouseDbContext = devHouseDbContext;
    }
    public async Task<IEnumerable<Developer>> GetAllDevelopersAsync()
    {
        return await _devHouseDbContext.Developers.ToListAsync();
    }
    public async Task<Developer?> GetDeveloperByIdAsync(Guid id)
    {
        return await _devHouseDbContext.Developers.FindAsync(id);
    }
    public async Task<bool> CreateDeveloperAsync(Developer developerToCreate)
    {
        _devHouseDbContext.Developers.Add(developerToCreate);

        return await _devHouseDbContext.SaveChangesAsync() > 0;
    }
    public async Task<bool> UpdateDeveloperAsync(Developer developerToUpdate)
    {
        var existingDeveloper = await _devHouseDbContext.Developers.FindAsync(developerToUpdate.Id);
        if (existingDeveloper == null) return false;

        _devHouseDbContext.Entry(existingDeveloper).CurrentValues.SetValues(developerToUpdate);
        await _devHouseDbContext.SaveChangesAsync();
        return true;
    }
    public async Task<bool> DeleteDeveloperAsync(Guid id)
    {
        var developerToDelete = await _devHouseDbContext.Developers.FindAsync(id);
        if (developerToDelete != null)
        {
            _devHouseDbContext.Developers.Remove(developerToDelete);
            await _devHouseDbContext.SaveChangesAsync();
            return true;
        }
        return false;
    }


}