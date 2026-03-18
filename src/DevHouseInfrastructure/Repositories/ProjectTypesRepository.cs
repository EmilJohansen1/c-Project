using DevHouseDomain.Interfaces.InterfaceRepositories;
using DevHouseDomain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevHouseInfrastructure.Repositories;

    public class ProjectTypesRepository : IProjectTypeRepository
{
    private readonly DevHouseDbContext _devHouseDbContext;
    
    public ProjectTypesRepository(DevHouseDbContext devHouseDbContext)
    {
        _devHouseDbContext = devHouseDbContext;
    }
    
    public async Task<ProjectType?> GetProjectTypeByNameAsync(string projectTypeName)
    {
        return await _devHouseDbContext.ProjectTypes.FirstOrDefaultAsync(pt => pt.Name == projectTypeName);
    }

    public async Task<IEnumerable<ProjectType>> GetAllProjectTypesAsync()
    {
        return await _devHouseDbContext.ProjectTypes.ToListAsync();
    }

    public async Task<ProjectType?> GetProjectTypeByIdAsync(Guid id)
    {
        return await _devHouseDbContext.ProjectTypes.FirstOrDefaultAsync(pt => pt.Id == id);
    }

    public async Task<bool> AddProjectTypeAsync(ProjectType projectTypeToAdd)
    {
        await _devHouseDbContext.ProjectTypes.AddAsync(projectTypeToAdd);
        await _devHouseDbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateProjectTypeAsync(ProjectType projectTypeToUpdate)
    {
        var existingProjectType = await _devHouseDbContext.ProjectTypes.FindAsync(projectTypeToUpdate.Id);
        if (existingProjectType == null) return false;

        _devHouseDbContext.Entry(existingProjectType).CurrentValues.SetValues(projectTypeToUpdate);
        await _devHouseDbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteProjectTypeAsync(Guid id)
    {
        var projectType = await _devHouseDbContext.ProjectTypes.FindAsync(id);
        if (projectType == null) return false;

        _devHouseDbContext.ProjectTypes.Remove(projectType);
        await _devHouseDbContext.SaveChangesAsync();
        return true;
    }
}