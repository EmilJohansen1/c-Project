using Microsoft.AspNetCore.Mvc;
using DevHouseDomain.Interfaces.InterfaceServices;
using DevHouseDomain.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace DevHouseApi.Controllers;

/// <summary>
/// Crud operations for projects
/// </summary>
[Route("api/[controller]")]
[ApiController]

public class ProjectController : ControllerBase
{
    private readonly IProjectService projectService;

    public ProjectController(IProjectService projectService)
    {
        this.projectService = projectService;
    }

/// <summary>
/// Get all projects
/// </summary>
/// <returns>A list of all projects</returns>
/// <response code="200">Projects retrieved successfully</response>
    [HttpGet("GetAllProjects")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllProjects()
    {
        var projects = await projectService.GetAllProjectsAsync();
        return Ok(projects);
    }

/// <summary>
/// Get a project by id
/// </summary>
/// <param name="id">The id of the project to retrieve</param>
/// <returns>The project if found, otherwise not found</returns>
/// <response code="200">Project retrieved successfully</response>
/// <response code="404">Project not found</response>
    [HttpGet("GetProjectById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]

    public async Task<IActionResult> GetProjectById([FromQuery] Guid id)
    {
        var project = await projectService.GetProjectByIdAsync(id);
        if (project == null)
        {
            return NotFound(new ApiResponseDto { Message = $"Project with id {id} not found." });
        }
        return Ok(project);
    }

/// <summary>
/// Add a new project
/// </summary>
/// <param name="projectDto">The project data to create</param>
/// <returns>The created project</returns>
/// <remarks>
/// Sample request:
/// {
/// "name": "Project Name",
/// "projectTypeName": "Project Type Name",
/// "teamName": "Team Name"
/// }
/// </remarks>
/// <response code="200">Project created successfully</response>
/// <response code="400">Invalid project data</response>
/// <response code="401">Unauthorized</response>
    [Authorize]
    [HttpPost("AddProject")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    
     public async Task<IActionResult> AddProject([FromBody] AddProjectDto projectDto)
    {
        var success = await projectService.AddProjectAsync(projectDto);
        if (!success)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to create project. Please check the provided data." });
        }
        return Ok(new ApiResponseDto { Message = "Project created successfully." });
    }

/// <summary>
/// Update an existing project
/// </summary>
/// <param name="projectDto">The project data to update</param>
/// <returns>The updated project</returns>
/// <remarks>
/// Sample request:
/// {
/// "id": "00000000-0000-0000-0000-000000000000",
/// "name": "Project Name",
/// "projectTypeId": "1111111-1111-1111-1111-111111111111",
/// "teamId": "2222222-2222-2222-2222-222222222222"
/// }
/// </remarks>
/// <response code="200">Project updated successfully</response>
/// <response code="400">Invalid project data</response>
/// <response code="401">Unauthorized</response>
    [Authorize]
    [HttpPut("UpdateProject")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    
    public async Task<IActionResult> UpdateProject([FromBody] ProjectDto projectDto)
    {
        var success = await projectService.UpdateProjectAsync(projectDto);
        if (!success)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to update project. Please check the provided data." });
        }
        return Ok(new ApiResponseDto { Message = "Project updated successfully." });
    }
/// <summary>
/// Delete a project by id
/// </summary>
/// <param name="id">The id of the project to delete</param>
/// <returns>Success if the project is deleted, otherwise bad request</returns>
/// <remarks>
/// Sample request:
/// {
/// "id": "00000000-0000-0000-0000-000000000000"
/// }
/// </remarks>
/// <response code="200">Project deleted successfully</response>
/// <response code="400">Failed to delete project</response>
/// <response code="401">Unauthorized</response>
    [Authorize]
    [HttpDelete("DeleteProject")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteProject([FromQuery] Guid id)
    {
        var success = await projectService.DeleteProjectAsync(id);
        if (!success)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to delete project. Please check the provided id." });
        }
        return Ok(new ApiResponseDto { Message = $"Project with id {id} deleted successfully." });
    }
}