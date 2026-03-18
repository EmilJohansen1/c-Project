namespace DevHouseDomain.Dtos;

public class DeveloperDto
{
    public Guid Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public Guid RoleId { get; set; }
    public Guid TeamId { get; set; }
}