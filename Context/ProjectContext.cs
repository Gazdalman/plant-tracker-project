using Microsoft.EntityFrameworkCore;
using PlantTracker.Model;

namespace PlantTracker;

public class ProjectContext : DbContext
{
    public ProjectContext(DbContextOptions<ProjectContext> options)
        : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Project> Projects { get; set; }
}
