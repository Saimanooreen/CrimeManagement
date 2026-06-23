using System;
using CrimeManagement.Application.Interfaces.Repositories;
using CrimeManagement.Core.Entities;
using CrimeManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CrimeManagement.Infrastructure.Repositories;

public class OfficerRepository : IOfficerRepository
{
    private readonly CrimeManagementDbContext _context;

    public OfficerRepository(
        CrimeManagementDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(User officer)
    {
        await _context.Users.AddAsync(officer);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
    public async Task<User?> GetByIdAsync(int officerId)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u =>
                u.UserId == officerId);
    }

    public Task DeleteAsync(User officer)
    {
        _context.Users.Remove(officer);

        return Task.CompletedTask;
    }
    public Task UpdateAsync(User officer)
    {
        _context.Users.Update(officer);

        return Task.CompletedTask;
    }

    public async Task<List<User>>
 GetAllActiveOfficersAsync()
    {
        return await _context.Users
            .Include(u => u.AssignedIncidents)
            .Where(u =>
                u.Role ==
                    CrimeManagement.Core.Enums.UserRole.Officer
                &&
                u.IsActive)
            .ToListAsync();
    }
    public async Task<User?>
    GetOfficerWithIncidentsAsync(
        int officerId)
    {
        return await _context.Users
            .Include(u => u.AssignedIncidents)
            .FirstOrDefaultAsync(u =>
                u.UserId == officerId
                &&
                u.Role ==
                    CrimeManagement.Core.Enums
                        .UserRole.Officer);
    }
}