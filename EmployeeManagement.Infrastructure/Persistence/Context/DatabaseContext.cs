using EmployeeManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Persistence.Context;

internal partial class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    internal virtual DbSet<Department> Department { get; set; }
    internal virtual DbSet<Employee> Employee { get; set; }
    internal virtual DbSet<JobTitle> JobTitle { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DatabaseContext).Assembly);
    }
}
