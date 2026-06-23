using System;
using System.Collections.Generic;
using System.Text;
using CrimeManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrimeManagement.Infrastructure.Configurations;

public class IncidentStatusHistoryConfiguration : IEntityTypeConfiguration<IncidentStatusHistory>
{
    public void Configure(EntityTypeBuilder<IncidentStatusHistory> builder)
    {
        builder.HasKey(x => x.IncidentStatusHistoryId);

        builder.Property(x => x.Remarks)
               .HasMaxLength(1000);

        builder.HasOne(x => x.Incident)
               .WithMany()
               .HasForeignKey(x => x.IncidentId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
