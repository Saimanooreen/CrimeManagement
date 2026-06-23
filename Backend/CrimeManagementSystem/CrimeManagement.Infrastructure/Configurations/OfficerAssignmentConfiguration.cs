using System;
using System.Collections.Generic;
using System.Text;
using CrimeManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrimeManagement.Infrastructure.Configurations;

public class OfficerAssignmentConfiguration : IEntityTypeConfiguration<OfficerAssignment>
{
    public void Configure(EntityTypeBuilder<OfficerAssignment> builder)
    {
        builder.HasKey(x => x.OfficerAssignmentId);

        builder.HasOne(x => x.Incident)
               .WithMany()
               .HasForeignKey(x => x.IncidentId);

        builder.HasOne(x => x.Officer)
               .WithMany()
               .HasForeignKey(x => x.OfficerId);
    }
}
