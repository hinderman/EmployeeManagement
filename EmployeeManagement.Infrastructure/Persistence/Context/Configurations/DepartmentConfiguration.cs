using EmployeeManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Persistence.Context.Configurations
{
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("department");

            builder.HasKey(e => e.Id).HasName("pk_department");

            builder.HasIndex(e => e.Name, "uq_department_name").IsUnique();

            builder.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("(newid())");
            builder.Property(e => e.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            builder.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("(sysutcdatetime())", "df_department_created_at");
        }
    }
}