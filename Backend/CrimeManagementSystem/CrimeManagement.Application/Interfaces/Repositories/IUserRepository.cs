using System;
using CrimeManagement.Core.Entities;

namespace CrimeManagement.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task<User?> GetByIdAsync(int userId);

    Task AddAsync(User user);

    Task SaveChangesAsync();
}
