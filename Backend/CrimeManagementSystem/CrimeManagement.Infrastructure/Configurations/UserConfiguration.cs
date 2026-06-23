using System;
using CrimeManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrimeManagement.Infrastructure.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.UserId);

        builder.Property(x => x.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.Email)
               .IsRequired()
               .HasMaxLength(150);

        builder.HasIndex(x => x.Email)
               .IsUnique();

        builder.Property(x => x.PasswordHash)
               .IsRequired();

        builder.Property(x => x.PhoneNumber)
               .HasMaxLength(15);

        builder.Property(x => x.Address)
               .HasMaxLength(500);

        builder.Property(x => x.AadhaarNumber)
               .HasMaxLength(12);

        builder.Property(x => x.PanNumber)
               .HasMaxLength(10);

        builder.Property(x => x.ProfilePictureUrl)
               .HasMaxLength(500);
    }
}
