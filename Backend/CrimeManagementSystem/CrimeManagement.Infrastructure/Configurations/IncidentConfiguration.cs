using System;
using System.Collections.Generic;
using System.Text;
using CrimeManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrimeManagement.Infrastructure.Configurations;

public class IncidentConfiguration : IEntityTypeConfiguration<Incident>
{
    public void Configure(EntityTypeBuilder<Incident> builder)
    {
        builder.HasKey(x => x.IncidentId);

        builder.Property(x => x.IncidentNumber)
               .IsRequired()
               .HasMaxLength(50);

        builder.HasIndex(x => x.IncidentNumber)
               .IsUnique();

        builder.Property(x => x.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(x => x.Description)
               .IsRequired()
               .HasMaxLength(2000);

        builder.Property(x => x.EvidenceImagePath)
               .HasMaxLength(500);

        builder.HasOne(x => x.User)
               .WithMany(x => x.ReportedIncidents)
               .HasForeignKey(x => x.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Officer)
               .WithMany(x => x.AssignedIncidents)
               .HasForeignKey(x => x.OfficerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.IncidentType)
         .WithMany(x => x.Incidents)
         .HasForeignKey(x => x.IncidentTypeId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}
