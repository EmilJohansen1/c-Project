using Microsoft.AspNetCore.Mvc;
using DevHouseDomain.Interfaces.InterfaceServices;
using DevHouseDomain.Dtos;
using DevHouseDomain.Interfaces.InterfaceRepositories;
using System.Runtime.CompilerServices;

namespace DevHouseApi.Controllers;

[Route("api/[controller]")]
[ApiController]

public class DeveloperController : ControllerBase
{
    private IDeveloperService _developerService;

    public DeveloperController(IDeveloperService developerService)
    {
        _developerService = developerService;
    }

    [HttpGet("GetAllDevelopers")]
    public async Task<ActionResult<IEnumerable<DeveloperDto>>> Get()
    {
        var developers = await _developerService.GetAllDevelopersAsync();
        return Ok(developers);
    }
    [HttpGet("GetDeveloperById/{id}")]
    public async Task<ActionResult<DeveloperDto>> GetDeveloperByIdAsync(Guid id)
    {
        var developer = await _developerService.GetDeveloperByIdAsync(id);
        if (developer == null)
        {
            return NotFound($"Developer with id {id} not found.");
        }
        return Ok(developer);
    }
    [HttpPost("CreateDeveloper")]
    public async Task<ActionResult> AddDeveloperAsync([FromBody] DeveloperDto developerDto)
    {
        var result = await _developerService.AddDeveloperAsync(developerDto);
        if (!result)
        {
            return BadRequest("Failed to create developer.");
        }
        return Ok("Developer created successfully." + developerDto);
    }
    [HttpPut("UpdateDeveloper")]
    public async Task<ActionResult> UpdateDeveloperAsync([FromBody] DeveloperDto developerDto)
    {
        var result = await _developerService.UpdateDeveloperAsync(developerDto);

        if (!result)
        {
            return BadRequest("Failed to update developer.");
        }
        return Ok("Developer updated successfully.");
    }
    [HttpDelete("DeleteDeveloper/{id}")]
    public async Task<ActionResult> DeleteDeveloperAsync([FromQuery]Guid id)
    {
        var result = await _developerService.DeleteDeveloperAsync(id);

        if (!result)
        {
            return BadRequest("Failed to delete developer.");
        }
        return Ok("Developer deleted successfully.");
    }
}