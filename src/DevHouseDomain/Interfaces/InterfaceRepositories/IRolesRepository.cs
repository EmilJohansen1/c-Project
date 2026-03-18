using DevHouseDomain.Entities;

namespace DevHouseDomain.Interfaces.InterfaceRepositories;

public interface IRolesRepository
{
    Task<IEnumerable<Role>> GetAllRolesAsync();
    Task<Role?> GetRoleByIdAsync(Guid id);
    Task<Role?> GetRoleByNameAsync(string roleName);
    Task<bool> AddRoleAsync(Role roleToAdd);
    Task<bool> UpdateRoleAsync(Role roleToUpdate);
    Task<bool> DeleteRoleAsync(Guid id);
}