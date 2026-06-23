using System;
using CrimeManagement.Core.Entities;

namespace CrimeManagement.Application.Interfaces.Repositories;

public interface IOfficerAssignmentRepository
{
    Task AddAsync(
        OfficerAssignment assignment);

    Task SaveChangesAsync();
}
