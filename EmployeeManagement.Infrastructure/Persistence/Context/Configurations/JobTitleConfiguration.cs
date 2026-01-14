using EmployeeManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Persistence.Context.Configurations
{
    internal class JobTitleConfiguration : IEntityTypeConfiguration<JobTitle>
    {
        public void Configure(EntityTypeBuilder<JobTitle> builder)
        {
            builder.ToTable("job_title");

            builder.HasKey(e => e.Id).HasName("pk_job_title");

            builder.HasIndex(e => e.Name, "uq_job_title_name").IsUnique();

            builder.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("(newid())");
            builder.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("(sysutcdatetime())", "df_job_title_created_at");
            builder.Property(e => e.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        }
    }
}