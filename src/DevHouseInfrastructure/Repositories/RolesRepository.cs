using Microsoft.EntityFrameworkCore;
using DevHouseDomain.Entities;
using DevHouseDomain.Interfaces.InterfaceRepositories;


namespace DevHouseInfrastructure.Repositories;

public class RolesRepository : IRolesRepository
{
    private readonly DevHouseDbContext _devHouseDbContext;
    
    public RolesRepository(DevHouseDbContext devHouseDbContext)
    {
        _devHouseDbContext = devHouseDbContext;
    }
    
    public async Task<Role?> GetRoleByNameAsync(string roleName)
    {
        return await _devHouseDbContext.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
    }

    public async Task<IEnumerable<Role>> GetAllRolesAsync()
    {
        return await _devHouseDbContext.Roles.ToListAsync();
    }

    public async Task<Role?> GetRoleByIdAsync(Guid id)
    {
        return await _devHouseDbContext.Roles.FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<bool> AddRoleAsync(Role roleToAdd)
    {
        await _devHouseDbContext.Roles.AddAsync(roleToAdd);
        await _devHouseDbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateRoleAsync(Role roleToUpdate)
    {
        var existingRole = await _devHouseDbContext.Roles.FindAsync(roleToUpdate.Id);
        if (existingRole == null) return false;

        _devHouseDbContext.Entry(existingRole).CurrentValues.SetValues(roleToUpdate);
        await _devHouseDbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteRoleAsync(Guid id)
    {
        var role = await _devHouseDbContext.Roles.FindAsync(id);
        if (role == null) return false;

        _devHouseDbContext.Roles.Remove(role);
        await _devHouseDbContext.SaveChangesAsync();
        return true;
    }
}