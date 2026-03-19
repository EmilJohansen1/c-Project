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

public class TeamController : ControllerBase
{
    private readonly ITeamServices _teamServices;

    public TeamController(ITeamServices teamServices)
    {
        _teamServices = teamServices;
    }

/// <summary>
/// Get all teams
/// </summary>
/// <returns>A list of all teams</returns>
/// <response code="200">Teams retrieved successfully</response>
/// <response code="404">No teams found</response>
    [HttpGet("GetAllTeams")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<TeamDto>>> Get()
    {
        var teams = await _teamServices.GetAllTeamsAsync();
        return Ok(teams);
    }

/// <summary>
/// Get a team by id
/// </summary>
/// <param name="id">The id of the team to retrieve</param>
/// <returns>The team if found, otherwise not found</returns>
/// <response code="200">Team retrieved successfully</response>
/// <response code="404">Team not found</response>
    [HttpGet("GetTeamById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TeamDto>> GetTeamByIdAsync([FromQuery] Guid id)
    {
        var team = await _teamServices.GetTeamByIdAsync(id);
        if (team == null)
        {
            return NotFound(new ApiResponseDto { Message = $"Team with id {id} not found." });
        }
        return Ok(team);
     }
/// <summary>
/// Create a new team
/// </summary>
/// <param name="teamDto">The team data</param>
/// <returns>Success if the team is created, otherwise bad request</returns>
/// 
/// <remarks>
/// Sample request:
/// {
///   "name": "Test Team"}
/// </remarks>
/// <response code="200">Team created successfully</response>
/// <response code="400">Failed to create team</response>
/// <response code="401">Unauthorized</response>
    [Authorize]
    [HttpPost("AddTeam")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> AddTeamAsync([FromBody] AddTeamDto teamDto)
    {
        var success = await _teamServices.AddTeamAsync(teamDto);
        if (!success)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to create team." });
        }
        return Ok(new ApiResponseDto { Message = $"Team created successfully : {teamDto.Name}" });
    }
/// <summary>
/// Update an existing team
/// </summary>
/// <param name="teamDto">The team data</param>
/// <returns>Success if the team is updated, otherwise bad request</returns>
/// <remarks>
/// Sample request:
/// {
///  "id": "team-id",
///  "name": "Updated Team"
/// }
/// </remarks>
/// <response code="200">Team updated successfully</response>
/// <response code="400">Failed to update team</response>
/// <response code="401">Unauthorized</response>
    [Authorize]
    [HttpPut("UpdateTeam")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> UpdateTeamAsync([FromBody] TeamDto teamDto)
    {
        var success = await _teamServices.UpdateTeamAsync(teamDto);
        if (!success)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to update team." });
        }
        return Ok(new ApiResponseDto { Message = $"Team updated successfully : {teamDto.Name} {teamDto.Id}" });
    }
/// <summary>
/// Delete a team by id
/// </summary>
/// <param name="id">The id of the team to delete</param>
/// <returns>Success if the team is deleted, otherwise bad request</returns>
/// <remarks>
/// Sample request:
/// {
/// "id": "team-id"
/// }
/// </remarks>
/// <response code="200">Team deleted successfully</response>
/// <response code="400">Failed to delete team</response>
/// <response code="401">Unauthorized</response>
/// <response code="500">Internal server error</response>
    [Authorize]
    [HttpDelete("DeleteTeam")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteTeamAsync([FromQuery] Guid id)
    {
        var success = await _teamServices.DeleteTeamAsync(id);
        if (!success)
        {
            return BadRequest(new ApiResponseDto { Message = "Failed to delete team." });
        }
        return Ok(new ApiResponseDto { Message = $"Team deleted successfully : {id}" });
    }
}