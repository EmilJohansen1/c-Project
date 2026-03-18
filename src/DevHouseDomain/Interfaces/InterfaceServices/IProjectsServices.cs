using DevHouseDomain.Entities;
using DevHouseDomain.Dtos;

namespace DevHouseDomain.Interfaces.InterfaceServices;

public interface IProjectService
{
    Task<IEnumerable<ProjectDto>> GetAllProjectsAsync();
    Task<ProjectDto?> GetProjectByIdAsync(Guid id);
    Task<bool> AddProjectAsync(AddProjectDto projectDto);
    Task<bool> UpdateProjectAsync(ProjectDto projectDto);
    Task<bool> DeleteProjectAsync(Guid id);
    ProjectDto MapToProjectDto(Project entityProject);
    Project MapToProjectEntity(ProjectDto dtoProject);
}
