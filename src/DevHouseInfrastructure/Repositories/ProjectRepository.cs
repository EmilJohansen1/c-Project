using Microsoft.EntityFrameworkCore;
using DevHouseDomain.Entities;
using DevHouseDomain.Interfaces.InterfaceRepositories;

namespace DevHouseInfrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
   private readonly DevHouseDbContext _devHouseDbContext;
    
    public ProjectRepository(DevHouseDbContext devHouseDbContext)
    {
        _devHouseDbContext = devHouseDbContext;
    }
    public async Task<IEnumerable<Project>> GetAllProjectsAsync()
    {
        return await _devHouseDbContext.Projects.ToListAsync();
    }
    public async Task<Project?> GetProjectByIdAsync(Guid id)
    {
        return await _devHouseDbContext.Projects.FindAsync(id);
    }
    public async Task<bool> AddProjectAsync(Project projectToAdd)
    {
        _devHouseDbContext.Projects.Add(projectToAdd);

        return await _devHouseDbContext.SaveChangesAsync() > 0;
    }
    public async Task<bool> UpdateProjectAsync(Project projectToUpdate)
    {
        var existingProject = await _devHouseDbContext.Projects.FindAsync(projectToUpdate.Id);
        if (existingProject == null) return false;

        _devHouseDbContext.Entry(existingProject).CurrentValues.SetValues(projectToUpdate);
        await _devHouseDbContext.SaveChangesAsync();
        return true;
    }
    public async Task<bool> DeleteProjectAsync(Guid id)
    {
        var projectToDelete = await _devHouseDbContext.Projects.FindAsync(id);
        if (projectToDelete != null)
        {
            _devHouseDbContext.Projects.Remove(projectToDelete);
            await _devHouseDbContext.SaveChangesAsync();
            return true;
        }
        return false;
    }
}