using Microsoft.AspNetCore.Mvc;
using DevHouseDomain.Interfaces.InterfaceServices;
using DevHouseDomain.Dtos;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using DevHouseDomain.Entities;

namespace DevHouseApi.Controllers;

/// <summary>
/// Controller for managing roles in the DevHouse application.
/// </summary>
[Route("api/[controller]")]
[ApiController]

public class RoleController : ControllerBase
{
    private readonly IRolesServices _rolesServices;

    public RoleController(IRolesServices rolesServices)
    {
        _rolesServices = rolesServices;
    }

/// <summary>
/// Get all roles
/// </summary>
/// <returns>A list of all roles</returns>
/// <response code="200">Roles retrieved successfully</response>
/// <response code="404">No roles found</response>
    [HttpGet("GetAllRoles")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<RoleDto>>> Get()
    {
        var roles = await _rolesServices.GetAllRolesAsync();
        return Ok(roles);
    }

/// <summary>
/// Get a role by id
/// </summary>
/// <param name="id">The id of the role to retrieve</param>
/// <returns>The role if found, otherwise not found</returns>
/// <response code="200">Role retrieved successfully</response>
/// <response code="404">Role not found</response>
    [HttpGet("GetRoleById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoleDto>> GetRoleByIdAsync([FromQuery] Guid id)
    {
        var role = await _rolesServices.GetRoleByIdAsync(id);
        if (role == null)

        {
            return NotFound(new ApiResponseDto { Message = $"Role with id {id} not found." });
        }
        return Ok(role);
     }
/// <summary>
/// Create a new role
/// </summary>
/// <param name="roleDto">The role data</param>
/// <returns>Success if the role is created, otherwise bad request</returns>
/// <remarks>
/// Sample request:
/// {
///   "name": "Test Role"}
/// </remarks>
/// <response code="200">Role created successfully</response>
/// <response code="400">Failed to create role</response>
    [HttpPost("AddRole")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> AddRoleAsync([FromBody] AddRoleDto roleDto)
    {
        var success = await _rolesServices.AddRoleAsync(roleDto);
        if (!success)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to create role." });
        }
        return Ok(new ApiResponseDto { Message = $"Role created successfully : {roleDto.Name}" });
    }
/// <summary>
/// Update an existing role
/// </summary>
/// <param name="roleDto">The role data</param>
/// <returns>Success if the role is updated, otherwise bad request</returns>
/// <remarks>
/// Sample request:
/// {
///  "id": "role-id",
///  "name": "Updated Role"
/// }
/// </remarks>
/// <response code="200">Role updated successfully</response>
/// <response code="400">Failed to update role</response>
    [HttpPut("UpdateRole")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> UpdateRoleAsync([FromBody] RoleDto roleDto)
    {
        var success = await _rolesServices.UpdateRoleAsync(roleDto);
        if (!success)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to update role." });
        }
        return Ok(new ApiResponseDto { Message = $"Role updated successfully : {roleDto.Name}" });
    }
/// <summary>
/// Delete a role by id
/// </summary>
/// <param name="id">The id of the role to delete</param>
/// <returns>Success if the role is deleted, otherwise bad request</returns>
/// <remarks>
/// Sample request:
/// {
/// "id": "role-id"
/// }
/// </remarks>
/// <response code="200">Role deleted successfully</response>
/// <response code="400">Failed to delete role</response>
    [HttpDelete("DeleteRole")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> DeleteRoleAsync([FromQuery] Guid id)
    {
        var success = await _rolesServices.DeleteRoleAsync(id);
        if (!success)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to delete role." });
        }
        return Ok(new ApiResponseDto { Message = $"Role deleted successfully : {id}" });
    }
}