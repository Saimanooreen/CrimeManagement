using System;
using CrimeManagement.Application.DTOs.Officer;

namespace CrimeManagement.Application.Interfaces.Services;

public interface IOfficerService
{
    Task CreateOfficerAsync(
        CreateOfficerDto dto);
    Task DeleteOfficerAsync(int officerId);
    Task<List<OfficerSummaryDto>>
    GetAllOfficersAsync();
    Task<List<OfficerIncidentDto>>
    GetOfficerIncidentsAsync(
        int officerId);
}
