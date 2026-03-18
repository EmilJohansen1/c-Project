using DevHouseDomain.Entities;
using DevHouseDomain.Interfaces.InterfaceRepositories;
using DevHouseDomain.Interfaces.InterfaceServices;
using DevHouseDomain.Dtos;
using System.Xml.Schema;
using DevHouseInfrastructure.Repositories;
using System.Security.Policy;

namespace DevHouseApplication.Services;

public class ProjectsService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    private readonly IProjectTypeRepository _projectTypeRepository;
    private readonly ITeamRepository _teamRepository;

    public ProjectsService(
        IProjectRepository projectRepository, 
        IProjectTypeRepository projectTypesRepository, 
        ITeamRepository teamsRepository)
    {
        _projectRepository = projectRepository;
        _projectTypeRepository = projectTypesRepository;
        _teamRepository = teamsRepository;
    }
    public async Task<IEnumerable<ProjectDto>> GetAllProjectsAsync()
    {
        var dbProjects = await _projectRepository.GetAllProjectsAsync();
        return dbProjects.Select(p => MapToProjectDto(p));
    }
    public async Task<ProjectDto?> GetProjectByIdAsync(Guid id)
    {
        var dbProject = await _projectRepository.GetProjectByIdAsync(id);
        if (dbProject != null)
        {
            return MapToProjectDto(dbProject);
        }
        return null;
    }

    public async Task<bool> AddProjectAsync(AddProjectDto projectDto)
    {
        var projectType = await _projectTypeRepository.GetProjectTypeByNameAsync(projectDto.ProjectTypeName ?? "");
        var team = await _teamRepository.GetTeamByNameAsync(projectDto.TeamName ?? "");

        if (projectType == null || team == null)
        {
            return false;
        }

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = projectDto.Name,
            ProjectTypeId = projectType.Id,
            TeamId = team.Id
        };

        return await _projectRepository.AddProjectAsync(project);
    }

    public async Task<bool> UpdateProjectAsync(ProjectDto projectDto)
    {
        var projectToUpdate = MapToProjectEntity(projectDto);
        return await _projectRepository.UpdateProjectAsync(projectToUpdate);
    }

    public async Task<bool> DeleteProjectAsync(Guid id)
    {
        return await _projectRepository.DeleteProjectAsync(id);
    }

    public ProjectDto MapToProjectDto(Project EntityProject)
    {
        return new ProjectDto
        {
            Id = EntityProject.Id,
            Name = EntityProject.Name,
            ProjectTypeId = EntityProject.ProjectTypeId,
            TeamId = EntityProject.TeamId
        };
    }
    public Project MapToProjectEntity(ProjectDto dtoProject)
    {
        return new Project
        {
            Id = dtoProject.Id,
            Name = dtoProject.Name,
            ProjectTypeId = dtoProject.ProjectTypeId,
            TeamId = dtoProject.TeamId
        };
    }
}