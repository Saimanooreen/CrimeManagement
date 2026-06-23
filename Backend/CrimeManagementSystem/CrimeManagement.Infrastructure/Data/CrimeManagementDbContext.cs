using System;
using System.Collections.Generic;
using System.Text;
using CrimeManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using CrimeManagement.Infrastructure.Configurations;

namespace CrimeManagement.Infrastructure.Data;

public class CrimeManagementDbContext : DbContext
{
    public CrimeManagementDbContext(DbContextOptions<CrimeManagementDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Incident> Incidents => Set<Incident>();

    public DbSet<IncidentType> IncidentTypes => Set<IncidentType>();

    public DbSet<OfficerAssignment> OfficerAssignments => Set<OfficerAssignment>();

    public DbSet<IncidentStatusHistory> IncidentStatusHistories => Set<IncidentStatusHistory>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new IncidentTypeConfiguration());
        modelBuilder.ApplyConfiguration(new IncidentConfiguration());
        modelBuilder.ApplyConfiguration(new OfficerAssignmentConfiguration());
        modelBuilder.ApplyConfiguration(new IncidentStatusHistoryConfiguration());
        modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());
        modelBuilder.ApplyConfiguration(new PasswordResetTokenConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}
