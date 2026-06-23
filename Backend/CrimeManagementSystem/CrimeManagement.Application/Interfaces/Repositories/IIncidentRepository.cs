using System;
using CrimeManagement.Core.Entities;

namespace CrimeManagement.Application.Interfaces.Repositories;

public interface IIncidentRepository
{
    Task AddAsync(Incident incident);

    Task SaveChangesAsync();

    Task<List<Incident>> GetAllAsync();

    Task<List<Incident>> GetByUserIdAsync(int userId);

    Task<List<Incident>> GetByOfficerIdAsync(int officerId);
    Task<Incident?> GetByIdAsync(int incidentId);
    Task UpdateAsync(Incident incident);
}