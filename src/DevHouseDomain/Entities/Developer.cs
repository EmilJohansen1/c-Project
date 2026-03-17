namespace DevHouseDomain.Entities;

public class Developer
{
    public Guid Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    public Guid RoleId { get; set; }
    public Role? Role { get; set; }

    public Guid TeamId { get; set; }
    public Team? Team { get; set; }
}