namespace DevHouseDomain.Entities;

public class Role
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public virtual ICollection<Developer>? Developers { get; set; }
}