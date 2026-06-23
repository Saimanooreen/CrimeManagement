using System;
using CrimeManagement.Application.Interfaces.Repositories;
using CrimeManagement.Core.Entities;
using CrimeManagement.Infrastructure.Data;

namespace CrimeManagement.Infrastructure.Repositories;

public class OfficerAssignmentRepository
    : IOfficerAssignmentRepository
{
    private readonly CrimeManagementDbContext _context;

    public OfficerAssignmentRepository(
        CrimeManagementDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        OfficerAssignment assignment)
    {
        await _context.OfficerAssignments
            .AddAsync(assignment);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}