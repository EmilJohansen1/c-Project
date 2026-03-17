using Microsoft.EntityFrameworkCore;
using DevHouseDomain.Entities;
using DevHouseDomain.Interfaces.InterfaceRepositories;

namespace DevHouseInfrastructure.Repositories;

public class ProjectRepository : IProjectsRepository
{
    private readonly DevHouseDbContext _devHouseDbContext;
    
    public ProjectRepository(DevHouseDbContext devHouseDbContext)
    {
        _devHouseDbContext = devHouseDbContext;
    }
}