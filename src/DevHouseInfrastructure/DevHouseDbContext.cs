using Microsoft.EntityFrameworkCore;
using DevHouseDomain.Entities;


namespace DevHouseInfrastructure;

public class DevHouseDbContext : DbContext
{
    public DevHouseDbContext(DbContextOptions<DevHouseDbContext> options) : base(options)
    {
    }
    public DbSet<Developer> Developers { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectType> ProjectTypes { get; set; }

    public DbSet<Role> Roles { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Team>()
            .HasIndex(t => t.Name)
            .IsUnique();
        modelBuilder.Entity<Role>()
            .HasIndex(r => r.Name)
            .IsUnique();
        modelBuilder.Entity<ProjectType>()
            .HasIndex(pt => pt.Name)
            .IsUnique();
        modelBuilder.Entity<Project>()
            .HasOne(p => p.ProjectType)
            .WithMany(pt => pt.Projects)
            .HasForeignKey(p => p.ProjectTypeId)
            .OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<Project>()
            .HasOne(p => p.Team)
            .WithMany(t => t.Projects)
            .HasForeignKey(p => p.TeamId)
            .OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<Developer>()
            .HasOne(d => d.Team)
            .WithMany(t => t.Developers)
            .HasForeignKey(d => d.TeamId)
            .OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<Developer>()
            .HasOne(d => d.Role)
            .WithMany(r => r.Developers)
            .HasForeignKey(d => d.RoleId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
