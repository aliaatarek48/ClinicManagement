using ClinicManagement.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Api.Configurations;

public class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
{
    public void Configure(EntityTypeBuilder<Clinic> builder)
    {
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.HasIndex(c => c.Name).IsUnique();

        builder.Property(c => c.NameAr).IsRequired().HasMaxLength(100);
        builder.HasIndex(c => c.NameAr).IsUnique();                       // BR-24

        builder.Property(c => c.Specialty).IsRequired().HasMaxLength(100);
        builder.Property(c => c.SpecialtyAr).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Location).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Phone).IsRequired().HasMaxLength(20);
    }
}
