using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class ErrorLogConfiguration : IEntityTypeConfiguration<ErrorLogEntity>
{
    public void Configure(EntityTypeBuilder<ErrorLogEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TraceId).IsRequired().HasMaxLength(100);
        builder.Property(x => x.StatusCode).IsRequired();
        builder.Property(x => x.ExceptionType).IsRequired().HasMaxLength(500);
        builder.Property(x => x.Message).IsRequired();
        builder.Property(x => x.InnerExceptions);
        builder.Property(x => x.StackTrace);

        builder.Property(x => x.DatabaseSqlState).HasMaxLength(50);
        builder.Property(x => x.DatabaseConstraintName).HasMaxLength(500);
        builder.Property(x => x.DatabaseTableName).HasMaxLength(500);
        builder.Property(x => x.DatabaseColumnName).HasMaxLength(500);
        builder.Property(x => x.DatabaseDetail);

        builder.Property(x => x.HttpMethod).HasMaxLength(16);
        builder.Property(x => x.Path).HasMaxLength(2000);
        builder.Property(x => x.QueryString).HasMaxLength(2000);
        builder.Property(x => x.EndpointName).HasMaxLength(500);
        builder.Property(x => x.RequestBody);

        builder.Property(x => x.UserName).HasMaxLength(256);
        builder.Property(x => x.Roles).HasMaxLength(500);

        builder.Property(x => x.IpAddress).HasMaxLength(100);
        builder.Property(x => x.UserAgent).HasMaxLength(1000);
        builder.Property(x => x.EnvironmentName).HasMaxLength(100);
        builder.Property(x => x.MachineName).HasMaxLength(200);

        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => x.TraceId);
    }
}
