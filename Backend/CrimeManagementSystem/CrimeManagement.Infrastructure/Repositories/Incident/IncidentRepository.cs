using System;
using CrimeManagement.Application.Interfaces.Repositories;
using CrimeManagement.Core.Entities;
using CrimeManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CrimeManagement.Infrastructure.Repositories;

public class IncidentRepository : IIncidentRepository
{
    private readonly CrimeManagementDbContext _context;

    public IncidentRepository(
        CrimeManagementDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Incident incident)
    {
        await _context.Incidents.AddAsync(incident);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
    public async Task<List<Incident>> GetAllAsync()
    {
        return await _context.Incidents.ToListAsync();
    }

    public async Task<List<Incident>> GetByUserIdAsync(int userId)
    {
        return await _context.Incidents
            .Where(i => i.UserId == userId)
            .ToListAsync();
    }

    public async Task<List<Incident>> GetByOfficerIdAsync(int officerId)
    {
        return await _context.Incidents
            .Where(i => i.OfficerId == officerId)
            .ToListAsync();
    }
    public async Task<Incident?> GetByIdAsync(int incidentId)
    {
        return await _context.Incidents
            .Include(i => i.User)
            .FirstOrDefaultAsync(i =>
                i.IncidentId == incidentId);
    }
    public async Task UpdateAsync(Incident incident)
    {
        _context.Incidents.Update(incident);

        await Task.CompletedTask;
    }
}
