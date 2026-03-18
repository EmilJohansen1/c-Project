using DevHouseDomain.Entities;

namespace DevHouseDomain.Interfaces.InterfaceRepositories;

public interface IProjectRepository
{
    Task<IEnumerable<Project>> GetAllProjectsAsync();
    Task<Project?> GetProjectByIdAsync(Guid id);
    Task<bool> AddProjectAsync(Project projectToAdd);
    Task<bool> UpdateProjectAsync(Project projectToUpdate);
    Task<bool> DeleteProjectAsync(Guid id);
}