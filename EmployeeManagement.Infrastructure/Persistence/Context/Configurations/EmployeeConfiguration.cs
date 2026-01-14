using EmployeeManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Persistence.Context.Configurations
{
    internal class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("employee");

            builder.HasKey(e => e.Id).HasName("pk_employee");

            builder.HasIndex(e => e.DepartmentId, "ix_employee_department_id");
            builder.HasIndex(e => e.FullName, "ix_employee_full_name");
            builder.HasIndex(e => e.JobTitleId, "ix_employee_job_title_id");

            builder.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("(newid())");
            builder.Property(e => e.DepartmentId).HasColumnName("department_id").IsRequired();
            builder.Property(e => e.JobTitleId).HasColumnName("job_title_id").IsRequired();
            builder.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(200).IsRequired();
            builder.OwnsOne(e => e.Salary, money => { money.Property(m => m.Amount).HasColumnName("salary_amount").HasPrecision(18, 2).IsRequired(); });
            builder.Property(e => e.HiredAt).HasColumnName("hired_at").IsRequired();
            builder.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("(sysutcdatetime())", "df_employee_created_at");
            builder.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            builder.HasOne(d => d.Department)
                .WithMany()
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_employee_department_department_id");

            builder.HasOne(d => d.JobTitle)
                .WithMany()
                .HasForeignKey(d => d.JobTitleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_employee_job_title_job_title_id");
        }
    }
}