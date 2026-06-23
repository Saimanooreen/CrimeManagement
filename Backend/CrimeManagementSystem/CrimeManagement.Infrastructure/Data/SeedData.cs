using System;
using CrimeManagement.Core.Entities;
using CrimeManagement.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace CrimeManagement.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitializeAsync(CrimeManagementDbContext context)
    {
        await SeedIncidentTypesAsync(context);
        await SeedStationHeadAsync(context);
    }

    private static async Task SeedIncidentTypesAsync(
        CrimeManagementDbContext context)
    {
        if (await context.IncidentTypes.AnyAsync())
            return;

        var incidentTypes = new List<IncidentType>
        {
            new() { Name = "Murder" },
            new() { Name = "Theft" },
            new() { Name = "Missing Person" },
            new() { Name = "Report Abuse" },
            new() { Name = "Lost Property" },
            new() { Name = "Petit Larceny" },
            new() { Name = "Criminal Mischief" },
            new() { Name = "Graffiti" }
        };

        await context.IncidentTypes.AddRangeAsync(incidentTypes);

        await context.SaveChangesAsync();
    }

    private static async Task SeedStationHeadAsync(
        CrimeManagementDbContext context)
    {
        if (await context.Users.AnyAsync(x => x.Role == UserRole.StationHead))
            return;

        var stationHead = new User
        {
            Name = "System Administrator",
            Email = "admin@cms.com",
            PasswordHash =
            BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            PhoneNumber = "9999999999",
            Address = "Head Office",
            AadhaarNumber = "123456789012",
            PanNumber = "ABCDE1234F",
            DateOfBirth = new DateTime(1990, 1, 1),
            Age = 35,
            Role = UserRole.StationHead,
            IsActive = true
        };

        await context.Users.AddAsync(stationHead);

        await context.SaveChangesAsync();
    }
}