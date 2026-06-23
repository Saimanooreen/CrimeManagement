using System;
using CrimeManagement.Application.Interfaces.Repositories;
using CrimeManagement.Core.Entities;
using CrimeManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CrimeManagement.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly CrimeManagementDbContext _context;

    public UserRepository(CrimeManagementDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<User?> GetByIdAsync(int userId)
    {
        return await _context.Users
            .FirstOrDefaultAsync(x => x.UserId == userId);
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
