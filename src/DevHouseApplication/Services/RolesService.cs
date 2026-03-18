using DevHouseDomain.Entities;
using DevHouseDomain.Interfaces.InterfaceRepositories;
using DevHouseDomain.Interfaces.InterfaceServices;
using DevHouseDomain.Dtos;
using System.Xml.Schema;

namespace DevHouseApplication.Services;

public class RolesService : IRolesServices
{
    private readonly IRolesRepository _rolesRepository;

    public RolesService(IRolesRepository rolesRepository)
    {
        _rolesRepository = rolesRepository;
    }

    public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
    {
        var dbRoles = await _rolesRepository.GetAllRolesAsync();
        return dbRoles.Select(r => MapToRoleDto(r));
    }
    public async Task<RoleDto?> GetRoleByIdAsync(Guid id)
    {
        var dbRole = await _rolesRepository.GetRoleByIdAsync(id);
        if (dbRole != null)
        {
            return MapToRoleDto(dbRole);
        }
        return null;
    }
    public async Task<bool> AddRoleAsync(AddRoleDto roleDto)
    {
        var existingRole = await _rolesRepository.GetRoleByNameAsync(roleDto.Name ?? "");        
        if (existingRole != null)
        {
            return false;
        }

        var roleToCreate = new Role
        {
            Id = Guid.NewGuid(),
            Name = roleDto.Name
        };
        return await _rolesRepository.AddRoleAsync(roleToCreate);
        
    }
    public async Task<bool> UpdateRoleAsync(RoleDto roleDto)
    {
        var roleToUpdate = MapToRoleEntity(roleDto);
        return await _rolesRepository.UpdateRoleAsync(roleToUpdate);
    }
    public async Task<bool> DeleteRoleAsync(Guid id)
    {
        return await _rolesRepository.DeleteRoleAsync(id);
    }
    public RoleDto MapToRoleDto(Role entityRole)
    {
        return new RoleDto
        {
            Id = entityRole.Id,
            Name = entityRole.Name
        };
    }
    public Role MapToRoleEntity(RoleDto dtoRole)
    {
        return new Role
        {
            Id = dtoRole.Id,
            Name = dtoRole.Name
        };
    }
}

