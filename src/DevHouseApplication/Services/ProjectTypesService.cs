using DevHouseDomain.Entities;
using DevHouseDomain.Interfaces.InterfaceRepositories;
using DevHouseDomain.Interfaces.InterfaceServices;
using DevHouseDomain.Dtos;
using System.Xml.Schema;

namespace DevHouseApplication.Services;

public class ProjectTypesService : IProjectTypesServices
{
    private readonly IProjectTypeRepository _projectTypesRepository;

    public ProjectTypesService(IProjectTypeRepository projectTypesRepository)
    {
        _projectTypesRepository = projectTypesRepository;
    }

    public async Task<IEnumerable<ProjectTypeDto>> GetAllProjectTypesAsync()
    {
        var dbProjectTypes = await _projectTypesRepository.GetAllProjectTypesAsync();
        return dbProjectTypes.Select(pt => MapToProjectTypeDto(pt));
    }
    public async Task<ProjectTypeDto?> GetProjectTypeByIdAsync(Guid id)
    {
        var dbProjectType = await _projectTypesRepository.GetProjectTypeByIdAsync(id);
        if (dbProjectType != null)
        {
            return MapToProjectTypeDto(dbProjectType);
        }
        return null;
    }
    public async Task<bool> AddProjectTypeAsync(AddProjectTypeDto projectTypeDto)
    {
        var existingProjectType = await _projectTypesRepository.GetProjectTypeByNameAsync(projectTypeDto.Name ?? "");        
        if (existingProjectType != null)
        {
            return false;
        }

        var projectTypeToCreate = new ProjectType
        {
            Id = Guid.NewGuid(),
            Name = projectTypeDto.Name
        };
        return await _projectTypesRepository.AddProjectTypeAsync(projectTypeToCreate);
        
    }
    public async Task<bool> UpdateProjectTypeAsync(ProjectTypeDto projectTypeDto)
    {
        var projectTypeToUpdate = MapToProjectTypeEntity(projectTypeDto);
        return await _projectTypesRepository.UpdateProjectTypeAsync(projectTypeToUpdate);
    }
    public async Task<bool> DeleteProjectTypeAsync(Guid id)
    {
        return await _projectTypesRepository.DeleteProjectTypeAsync(id);
    }
    public ProjectTypeDto MapToProjectTypeDto(ProjectType entityProjectType)
    {
        return new ProjectTypeDto
        {
            Id = entityProjectType.Id,
            Name = entityProjectType.Name
        };
    }
    public ProjectType MapToProjectTypeEntity(ProjectTypeDto dtoProjectType)
    {
        return new ProjectType
        {
            Id = dtoProjectType.Id,
            Name = dtoProjectType.Name
        };
    }
}

