using EmployeeManagement.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Web.Data;

 /// <summary>
    /// The database context class for the Employee Management system.
    /// Inherits from <see cref="DbContext"/> and is used to configure entity mappings and 
    /// interact with the underlying database using Entity Framework Core.
    /// </summary>

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();

        /// <summary>
        /// Configures the entity models and relationships using the Fluent API.
        /// Overrides the default EF Core conventions.
        /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Employee entity
        modelBuilder.Entity<Employee>(entity =>
        {
             // Set primary key
            entity.HasKey(e => e.EmployeeId);

            // Ensure Email is unique for each employee
            entity.HasIndex(e => e.Email).IsUnique();

             // Set default value for IsActive column to true
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            // Configure DateOfJoining column to be stored as "date" type (without time)
            entity.Property(e => e.DateOfJoining).HasColumnType("date");
        });
    }
}
