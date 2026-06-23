using System;
using CrimeManagement.Application.DTOs.Incident;
using CrimeManagement.Application.Interfaces.Repositories;
using CrimeManagement.Application.Interfaces.Services;
using CrimeManagement.Core.Enums;
using CrimeManagement.Application.Exceptions;
using System.Linq;

namespace CrimeManagement.Application.Services.Incident;

public class IncidentService : IIncidentService
{
    private readonly IIncidentRepository _incidentRepository;
    private readonly IEmailService _emailService;

    public IncidentService(
    IIncidentRepository incidentRepository,
    IEmailService emailService)
    {
        _incidentRepository = incidentRepository;

        _emailService = emailService;
    }

    public async Task<IncidentResponseDto>
        CreateIncidentAsync(
            int userId,
            CreateIncidentDto dto)
    {
        var incident = new Core.Entities.Incident
        {
            IncidentNumber =
                $"INC-{DateTime.UtcNow.Ticks}",

            UserId = userId,

            IncidentTypeId = dto.IncidentTypeId,

            Title = dto.Title,

            Description = dto.Description,

            IncidentDate = dto.IncidentDate,

            Status = IncidentStatus.Initiated
        };

        await _incidentRepository.AddAsync(incident);

        await _incidentRepository.SaveChangesAsync();

        return new IncidentResponseDto
        {
            IncidentId = incident.IncidentId,
            IncidentNumber = incident.IncidentNumber,
            Title = incident.Title,
            Description = incident.Description,
            Status = incident.Status.ToString(),
            CreatedAt = incident.CreatedAt
        };
    }
    public async Task<List<IncidentResponseDto>>
    GetIncidentsAsync(
        int userId,
        string role)
    {
        List<Core.Entities.Incident> incidents;

        if (role == "StationHead")
        {
            incidents =
                await _incidentRepository.GetAllAsync();
        }
        else if (role == "Officer")
        {
            incidents =
                await _incidentRepository
                    .GetByOfficerIdAsync(userId);
        }
        else
        {
            incidents =
                await _incidentRepository
                    .GetByUserIdAsync(userId);
        }

        return incidents.Select(i =>
            new IncidentResponseDto
            {
                IncidentId = i.IncidentId,
                IncidentNumber = i.IncidentNumber,
                Title = i.Title,
                Description = i.Description,
                Status = i.Status.ToString(),
                CreatedAt = i.CreatedAt
            }).ToList();
    }

    public async Task<IncidentResponseDto?> GetIncidentByIdAsync(
    int incidentId,
    int userId,
    string role)
    {
        var incident =
            await _incidentRepository.GetByIdAsync(
                incidentId);

        if (incident == null)
        {
            return null;
        }

        // Station Head can view everything
        if (role == "StationHead")
        {
        }
        // Officer can view only assigned incidents
        else if (role == "Officer")
        {
            if (incident.OfficerId != userId)
            {
                return null;
            }
        }
        // User can view only own incidents
        else
        {
            if (incident.UserId != userId)
            {
                return null;
            }
        }

        return new IncidentResponseDto
        {
            IncidentId = incident.IncidentId,
            IncidentNumber = incident.IncidentNumber,
            Title = incident.Title,
            Description = incident.Description,
            Status = incident.Status.ToString(),
            CreatedAt = incident.CreatedAt
        };
    }
    public async Task UpdateIncidentStatusAsync(
    int userId,
    UpdateIncidentStatusDto dto)
    {
        var incident =
            await _incidentRepository
                .GetByIdAsync(dto.IncidentId);

        if (incident == null)
        {
            throw new NotFoundException("Incident not found");
        }

        if (incident.OfficerId != userId)
        {
            throw new Exception(
                "You are not assigned to this incident");
        }

        if (!Enum.TryParse<IncidentStatus>(
            dto.Status,
            true,
            out var newStatus))
        {
            throw new Exception("Invalid status");
        }

        incident.Status = newStatus;

        await _incidentRepository
            .UpdateAsync(incident);

        await _incidentRepository
            .SaveChangesAsync();
    }
    public async Task VerifyIncidentAsync(int incidentId)
    {
        var incident =
            await _incidentRepository
                .GetByIdAsync(incidentId);

        if (incident == null)
        {
            throw new NotFoundException(
                "Incident not found");
        }

        incident.Status =
            CrimeManagement.Core.Enums
                .IncidentStatus.Verified;

        await _incidentRepository
            .SaveChangesAsync();

        await _emailService.SendEmailAsync(
            incident.User.Email,
            "Incident Verified",
            $"Your incident '{incident.Title}' has been verified and closed successfully.");
    }
    public async Task<IncidentResponseDto?>
    GetIncidentByIdAsync(
        int incidentId)
    {
        var incident =
            await _incidentRepository
                .GetByIdAsync(incidentId);

        if (incident == null)
        {
            return null;
        }

        return new IncidentResponseDto
        {
            IncidentId = incident.IncidentId,
            IncidentNumber = incident.IncidentNumber,
            Title = incident.Title,
            Description = incident.Description,
            Status = incident.Status.ToString(),
            CreatedAt = incident.CreatedAt
        };
    }
}
