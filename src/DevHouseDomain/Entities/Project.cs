namespace DevHouseDomain.Entities;

public class Project
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public Guid ProjectTypeId { get; set; }
    public ProjectType? ProjectType { get; set; }
    public Guid TeamId { get; set; }
    public Team? Team { get; set; }
}