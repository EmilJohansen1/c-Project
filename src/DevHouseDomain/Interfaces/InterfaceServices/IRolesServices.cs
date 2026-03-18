using DevHouseDomain.Entities;
using DevHouseDomain.Dtos;

namespace DevHouseDomain.Interfaces.InterfaceServices;

public interface IRolesServices
{
    Task<IEnumerable<RoleDto>> GetAllRolesAsync();
    Task<RoleDto?> GetRoleByIdAsync(Guid id);
    Task<bool> AddRoleAsync(AddRoleDto roleDto);
    Task<bool> UpdateRoleAsync(RoleDto roleDto);
    Task<bool> DeleteRoleAsync(Guid id);
    RoleDto MapToRoleDto(Role entityRole);
    Role MapToRoleEntity(RoleDto dtoRole);
}