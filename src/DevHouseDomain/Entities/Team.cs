namespace DevHouseDomain.Entities;

public class Team
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public virtual ICollection<Developer>? Developers { get; set; }
    public virtual ICollection<Project>? Projects { get; set; }
}