using DevHouseDomain.Entities;

namespace DevHouseDomain.Interfaces.InterfaceRepositories;

public interface IProjectTypeRepository
{
    Task<IEnumerable<ProjectType>> GetAllProjectTypesAsync();
    Task<ProjectType?> GetProjectTypeByIdAsync(Guid id);
    Task<ProjectType?> GetProjectTypeByNameAsync(string projectTypeName);
    Task<bool> AddProjectTypeAsync(ProjectType projectTypeToAdd);
    Task<bool> UpdateProjectTypeAsync(ProjectType projectTypeToUpdate);
    Task<bool> DeleteProjectTypeAsync(Guid id);
}