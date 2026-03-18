using DevHouseDomain.Entities;
using DevHouseDomain.Dtos;

namespace DevHouseDomain.Interfaces.InterfaceServices;

public interface IProjectTypesServices

{
    Task<IEnumerable<ProjectTypeDto>> GetAllProjectTypesAsync();
    Task<ProjectTypeDto?> GetProjectTypeByIdAsync(Guid id);
    Task<bool> AddProjectTypeAsync(AddProjectTypeDto projectTypeDto);
    Task<bool> UpdateProjectTypeAsync(ProjectTypeDto projectTypeDto);
    Task<bool> DeleteProjectTypeAsync(Guid id);
    ProjectTypeDto MapToProjectTypeDto(ProjectType entityProjectType);
    ProjectType MapToProjectTypeEntity(ProjectTypeDto dtoProjectType);
}
