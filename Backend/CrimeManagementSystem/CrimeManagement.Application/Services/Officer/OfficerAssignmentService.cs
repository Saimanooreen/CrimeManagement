using System;
using CrimeManagement.Application.DTOs.Officer;
using CrimeManagement.Application.Interfaces.Repositories;
using CrimeManagement.Application.Interfaces.Services;
using CrimeManagement.Core.Entities;
using CrimeManagement.Application.Exceptions;

namespace CrimeManagement.Application.Services.Officer;

public class OfficerAssignmentService
    : IOfficerAssignmentService
{
    private readonly IOfficerAssignmentRepository
        _assignmentRepository;
    private readonly IIncidentRepository
    _incidentRepository;
    private readonly IOfficerRepository
    _officerRepository;
    public OfficerAssignmentService(
     IOfficerAssignmentRepository assignmentRepository,
     IIncidentRepository incidentRepository,
     IOfficerRepository officerRepository)
    {
        _assignmentRepository =
            assignmentRepository;

        _incidentRepository =
            incidentRepository;

        _officerRepository =
            officerRepository;
    }

    public async Task AssignOfficerAsync(
        AssignOfficerDto dto)
    {
        var assignment =
            new OfficerAssignment
            {
                IncidentId = dto.IncidentId,
                OfficerId = dto.OfficerId
            };

        await _assignmentRepository
            .AddAsync(assignment);

        await _assignmentRepository
            .SaveChangesAsync();
        var incident =
    await _incidentRepository
        .GetByIdAsync(dto.IncidentId);

        if (incident != null)
        {
            incident.OfficerId =
                dto.OfficerId;

            incident.Status =
                CrimeManagement.Core.Enums
                    .IncidentStatus.Active;

            await _incidentRepository
                .SaveChangesAsync();
        }
    }
    public async Task AutoAssignOfficerAsync(
    int incidentId)
    {
        var officers =
            await _officerRepository
                .GetAllActiveOfficersAsync();

        if (!officers.Any())
        {
            throw new NotFoundException(
                "No active officers available");
        }

        var selectedOfficer =
            officers
                .OrderBy(o =>
                    o.AssignedIncidents.Count(i =>
                        i.Status ==
                        CrimeManagement.Core.Enums
                            .IncidentStatus.Active))
                .First();

        await AssignOfficerAsync(
            new AssignOfficerDto
            {
                IncidentId = incidentId,
                OfficerId = selectedOfficer.UserId
            });
    }
}
