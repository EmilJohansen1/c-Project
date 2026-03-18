using Microsoft.AspNetCore.Mvc;
using DevHouseDomain.Interfaces.InterfaceServices;
using DevHouseDomain.Dtos;

namespace DevHouseApi.Controllers;

/// <summary>
/// Crud operations for developers
/// </summary>
[Route("api/[controller]")]
[ApiController]

public class DeveloperController : ControllerBase
{
    private readonly IDeveloperService _developerService;

    public DeveloperController(IDeveloperService developerService)
    {
        _developerService = developerService;
    }

/// <summary>
/// Get all developers
/// </summary>
/// <returns>A list of all developers</returns>
    [HttpGet("GetAllDevelopers")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DeveloperDto>>> Get()
    {
        var developers = await _developerService.GetAllDevelopersAsync();
        return Ok(developers);
    }
    /// <summary>
    /// Get a developer by id
    /// </summary>
    /// <param name="id">The id of the developer to retrieve</param>
    /// <returns>The developer if found, otherwise not found</returns>
    [HttpGet("GetDeveloperById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeveloperDto>> GetDeveloperByIdAsync([FromQuery] Guid id)
    {
        var developer = await _developerService.GetDeveloperByIdAsync(id);
        if (developer == null)

        {
            return NotFound(new ApiResponseDto { Message = $"Developer with id {id} not found." });
        }
        return Ok(developer);
    }
    /// <summary>
    /// Create a new developer
    /// </summary>
    /// <param name="developerDto">The developer data</param>
    /// <returns>Success if the developer is created, otherwise bad request</returns>
    /// <remarks>
    /// Sample request:
    /// {
    ///   "firstName": "Test",
    ///   "lastName": "Developer"}
    ///   "roleName": "Backend Developer",
    ///   "teamName": "Team A"
    /// }
    /// </remarks>
    [HttpPost("AddDeveloper")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> AddDeveloperAsync([FromBody] AddDeveloperDto developerDto)
    {
        var result = await _developerService.AddDeveloperAsync(developerDto);

        if (!result)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to create developer." });
        }
        return Ok(new ApiResponseDto { Message = $"Developer created successfully : {developerDto.FirstName} {developerDto.LastName}" });
    }
    /// <summary>
    /// Update an existing developer
    /// </summary>
    /// <param name="developerDto">The updated developer data</param>
    /// <returns>Success if the developer is updated, otherwise bad request</returns>
    /// <remarks>
    /// Sample request:
    /// {
    /// "Id": "00000000-0000-0000-0000-000000000001",
    ///  "firstName": "Updated",
    ///  "lastName": "Developer"}
    /// "roleId": "11111111-1111-1111-1111-111111111111",
    /// "teamId": "22222222-2222-2222-2222-222222222222"
    /// }
    [HttpPut("UpdateDeveloper")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> UpdateDeveloperAsync([FromBody] DeveloperDto developerDto)
    {
        var result = await _developerService.UpdateDeveloperAsync(developerDto);

        if (!result)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to update developer." });
        }
        return Ok(new ApiResponseDto { Message = $"Developer updated successfully : {developerDto.FirstName} {developerDto.LastName}" });
    }
    /// <summary>
    /// Delete a developer by id
    /// </summary>
    /// <param name="id">The id of the developer to delete</param>
    /// <returns>Success if the developer is deleted, otherwise bad request</returns>
    [HttpDelete("DeleteDeveloper")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> DeleteDeveloperAsync([FromQuery] Guid id)
    {
        var result = await _developerService.DeleteDeveloperAsync(id);

        if (!result)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to delete developer." });
        }
        return Ok(new ApiResponseDto { Message = $"Developer deleted successfully : {id}" });
    }
}