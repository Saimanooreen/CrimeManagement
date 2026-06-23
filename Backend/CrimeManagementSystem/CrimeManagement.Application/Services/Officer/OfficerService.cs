using BCrypt.Net;
using CrimeManagement.Application.DTOs.Officer;
using CrimeManagement.Application.Exceptions;
using CrimeManagement.Application.Interfaces.Repositories;
using CrimeManagement.Application.Interfaces.Services;
using CrimeManagement.Core.Entities;
using CrimeManagement.Core.Enums;

using System;

namespace CrimeManagement.Application.Services.Officer;

public class OfficerService : IOfficerService
{
    private readonly IOfficerRepository _officerRepository;

    public OfficerService(
        IOfficerRepository officerRepository)
    {
        _officerRepository = officerRepository;
    }

    public async Task CreateOfficerAsync(
        CreateOfficerDto dto)
    {
        var age =
            DateTime.Today.Year -
            dto.DateOfBirth.Year;

        if (dto.DateOfBirth.Date >
            DateTime.Today.AddYears(-age))
        {
            age--;
        }

        var officer = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    dto.Password),

            PhoneNumber = dto.PhoneNumber,

            Address = dto.Address,

            DateOfBirth = dto.DateOfBirth,

            Age = age,

            AadhaarNumber =
                dto.AadhaarNumber,

            PanNumber =
                dto.PanNumber,

            Role = UserRole.Officer,

            IsActive = true
        };

        await _officerRepository
            .AddAsync(officer);

        await _officerRepository
            .SaveChangesAsync();
    }
    public async Task DeleteOfficerAsync(
    int officerId)
    {
        var officer =
            await _officerRepository
                .GetByIdAsync(officerId);

        if (officer == null)
        {
            throw new NotFoundException(
                "Officer not found");
        }

        officer.IsActive = false;

        await _officerRepository
            .UpdateAsync(officer);

        await _officerRepository
            .SaveChangesAsync();
    }
    public async Task<List<OfficerSummaryDto>>
    GetAllOfficersAsync()
    {
        var officers =
            await _officerRepository
                .GetAllActiveOfficersAsync();

        return officers.Select(o =>
            new OfficerSummaryDto
            {
                OfficerId = o.UserId,
                Name = o.Name,
                Email = o.Email,

                ActiveCases =
                    o.AssignedIncidents
                        .Count(i =>
                            i.Status ==
                            IncidentStatus.Active)
            }).ToList();
    }
    public async Task<List<OfficerIncidentDto>>
    GetOfficerIncidentsAsync(
        int officerId)
    {
        var officer =
            await _officerRepository
                .GetOfficerWithIncidentsAsync(
                    officerId);

        if (officer == null)
        {
            throw new NotFoundException(
                "Officer not found");
        }

        return officer.AssignedIncidents
            .Select(i =>
                new OfficerIncidentDto
                {
                    IncidentId =
                        i.IncidentId,

                    IncidentNumber =
                        i.IncidentNumber,

                    Title =
                        i.Title,

                    Status =
                        i.Status.ToString()
                })
            .ToList();
    }
}