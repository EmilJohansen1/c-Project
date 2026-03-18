namespace DevHouseDomain.Dtos;

public class ProjectDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public Guid ProjectTypeId { get; set; }
    public Guid TeamId { get; set; }
}