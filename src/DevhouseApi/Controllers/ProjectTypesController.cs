using Microsoft.AspNetCore.Mvc;
using DevHouseDomain.Interfaces.InterfaceServices;
using DevHouseDomain.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace DevHouseApi.Controllers;

/// <summary>
/// Controller for managing roles in the DevHouse application.
/// </summary>
[Route("api/[controller]")]
[ApiController]

public class ProjectTypeController : ControllerBase
{
    private readonly IProjectTypesServices _projectTypeServices;

    public ProjectTypeController(IProjectTypesServices projectTypeServices)
    {
        _projectTypeServices = projectTypeServices;
    }

/// <summary>
/// Get all project types
/// </summary>
/// <returns>A list of all project types</returns>
/// <response code="200">Project types retrieved successfully</response>
/// <response code="404">No project types found</response>
    [HttpGet("GetAllProjectTypes")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<ProjectTypeDto>>> Get()
    {
        var projectTypes = await _projectTypeServices.GetAllProjectTypesAsync();
        return Ok(projectTypes);
    }

/// <summary>
/// Get a project type by id
/// </summary>
/// <param name="id">The id of the project type to retrieve</param>
/// <returns>The project type if found, otherwise not found</returns>
/// <response code="200">Project type retrieved successfully</response>
/// <response code="404">Project type not found</response>
    [HttpGet("GetProjectTypeById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectTypeDto>> GetProjectTypeByIdAsync([FromQuery] Guid id)
    {
        var projectType = await _projectTypeServices.GetProjectTypeByIdAsync(id);
        if (projectType == null)
        {
            return NotFound(new ApiResponseDto { Message = $"Project type with id {id} not found." });
        }
        return Ok(projectType);
     }
/// <summary>
/// Create a new project type
/// </summary>
/// <param name="projectTypeDto">The project type data</param>
/// <returns>Success if the project type is created, otherwise bad request</returns>
/// 
/// <remarks>
/// Sample request:
/// {
///   "name": "Test Project Type"}
/// </remarks>
/// <response code="200">Project type created successfully</response>
/// <response code="400">Failed to create project type</response>
/// <response code="401">Unauthorized</response>
    [Authorize]
    [HttpPost("AddProjectType")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> AddProjectTypeAsync([FromBody] AddProjectTypeDto projectTypeDto)
    {
        var success = await _projectTypeServices.AddProjectTypeAsync(projectTypeDto);
        if (!success)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to create project type." });
        }
        return Ok(new ApiResponseDto { Message = $"Project type created successfully : {projectTypeDto.Name}" });
    }
/// <summary>
/// Update an existing project type
/// </summary>
/// <param name="projectTypeDto">The project type data</param>
/// <returns>Success if the project type is updated, otherwise bad request</returns>
/// <remarks>
/// Sample request:
/// {
///  "id": "project-type-id",
///  "name": "Updated Project Type"
/// }
/// </remarks>
/// <response code="200">Project type updated successfully</response>
/// <response code="400">Failed to update project type</response>
/// <response code="401">Unauthorized</response>
    [Authorize]
    [HttpPut("UpdateProjectType")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> UpdateProjectTypeAsync([FromBody] ProjectTypeDto projectTypeDto)
    {
        var success = await _projectTypeServices.UpdateProjectTypeAsync(projectTypeDto);
        if (!success)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to update project type." });
        }
        return Ok(new ApiResponseDto { Message = $"Project type updated successfully : {projectTypeDto.Name} {projectTypeDto.Id}" });
    }
/// <summary>
/// Delete a project type by id
/// </summary>
/// <param name="id">The id of the project type to delete</param>
/// <returns>Success if the project type is deleted, otherwise bad request</returns>
/// <remarks>
/// Sample request:
/// {
/// "id": "project-type-id"
/// }
/// </remarks>
/// <response code="200">Project type deleted successfully</response>
/// <response code="400">Failed to delete project type</response>
/// <response code="401">Unauthorized</response>
    [Authorize]
    [HttpDelete("DeleteProjectType")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> DeleteProjectTypeAsync([FromQuery] Guid id)
    {
        var success = await _projectTypeServices.DeleteProjectTypeAsync(id);
        if (!success)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to delete project type." });
        }
        return Ok(new ApiResponseDto { Message = $"Project type deleted successfully : {id}" });
    }
}