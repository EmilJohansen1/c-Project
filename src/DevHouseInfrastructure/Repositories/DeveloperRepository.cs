using Microsoft.EntityFrameworkCore;
using DevHouseDomain.Entities;
using DevHouseDomain.Interfaces.InterfaceRepositories;


namespace DevHouseInfrastructure.Repositories;

public class DeveloperRepository : IDevelopersRepository
{
    private readonly DevHouseDbContext _devHouseDbContext;
    
    public DeveloperRepository(DevHouseDbContext devHouseDbContext)
    {
        _devHouseDbContext = devHouseDbContext;
    }
}