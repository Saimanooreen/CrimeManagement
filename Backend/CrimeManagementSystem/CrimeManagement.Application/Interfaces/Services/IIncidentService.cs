using System;
using CrimeManagement.Application.DTOs.Incident;

namespace CrimeManagement.Application.Interfaces.Services;

public interface IIncidentService
{
    Task<IncidentResponseDto> CreateIncidentAsync(
        int userId,
        CreateIncidentDto dto);
    Task<List<IncidentResponseDto>> GetIncidentsAsync(
    int userId,
    string role);
    Task<IncidentResponseDto?> GetIncidentByIdAsync(
    int incidentId,
    int userId,
    string role);
    Task UpdateIncidentStatusAsync(
    int userId,
    UpdateIncidentStatusDto dto);
    Task VerifyIncidentAsync(int incidentId);
    Task<IncidentResponseDto?> GetIncidentByIdAsync(
    int incidentId);
}
