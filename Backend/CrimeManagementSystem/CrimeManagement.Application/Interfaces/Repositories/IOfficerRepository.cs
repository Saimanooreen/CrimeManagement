using System;
using CrimeManagement.Core.Entities;

namespace CrimeManagement.Application.Interfaces.Repositories;

public interface IOfficerRepository
{
    Task AddAsync(User officer);

    Task SaveChangesAsync();
    Task<User?> GetByIdAsync(int officerId);

    Task DeleteAsync(User officer);
    Task UpdateAsync(User officer);
    Task<List<User>> GetAllActiveOfficersAsync();
    Task<User?> GetOfficerWithIncidentsAsync(
    int officerId);
}
