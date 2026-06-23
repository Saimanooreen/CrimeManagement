using System;
using CrimeManagement.Application.DTOs.Officer;

namespace CrimeManagement.Application.Interfaces.Services;

public interface IOfficerAssignmentService
{
    Task AssignOfficerAsync(
        AssignOfficerDto dto);
    Task AutoAssignOfficerAsync(
    int incidentId);
}
