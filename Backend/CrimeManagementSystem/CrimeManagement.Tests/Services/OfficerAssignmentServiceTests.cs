using System;
using Moq;
using NUnit.Framework;
using CrimeManagement.Application.DTOs.Officer;
using CrimeManagement.Application.Exceptions;
using CrimeManagement.Application.Interfaces.Repositories;
using CrimeManagement.Application.Services.Officer;
using CrimeManagement.Core.Entities;
using CrimeManagement.Core.Enums;

namespace CrimeManagement.Tests.Services;

[TestFixture]
public class OfficerAssignmentServiceTests
{
    private Mock<IOfficerAssignmentRepository>
        _assignmentRepositoryMock;

    private Mock<IIncidentRepository>
        _incidentRepositoryMock;

    private Mock<IOfficerRepository>
        _officerRepositoryMock;

    private OfficerAssignmentService
        _officerAssignmentService;

    [SetUp]
    public void Setup()
    {
        _assignmentRepositoryMock =
            new Mock<IOfficerAssignmentRepository>();

        _incidentRepositoryMock =
            new Mock<IIncidentRepository>();

        _officerRepositoryMock =
            new Mock<IOfficerRepository>();

        _officerAssignmentService =
            new OfficerAssignmentService(
                _assignmentRepositoryMock.Object,
                _incidentRepositoryMock.Object,
                _officerRepositoryMock.Object);
    }

    [Test]
    public async Task
    AssignOfficerAsync_Should_Assign_Officer()
    {
        // Arrange

        var incident =
            new Incident
            {
                IncidentId = 1,
                Status =
                    IncidentStatus.Initiated
            };

        _incidentRepositoryMock
            .Setup(x =>
                x.GetByIdAsync(1))
            .ReturnsAsync(incident);

        var dto =
            new AssignOfficerDto
            {
                IncidentId = 1,
                OfficerId = 5
            };

        // Act

        await _officerAssignmentService
            .AssignOfficerAsync(dto);

        // Assert

        Assert.That(
            incident.OfficerId,
            Is.EqualTo(5));

        Assert.That(
            incident.Status,
            Is.EqualTo(
                IncidentStatus.Active));

        _assignmentRepositoryMock.Verify(
            x => x.AddAsync(
                It.IsAny<OfficerAssignment>()),
            Times.Once);
    }

    [Test]
    public async Task
    AutoAssignOfficerAsync_Should_Assign_Least_Busy_Officer()
    {
        // Arrange

        var officers =
            new List<User>
            {
                new User
                {
                    UserId = 1,
                    AssignedIncidents =
                        new List<Incident>
                        {
                            new Incident
                            {
                                Status =
                                    IncidentStatus.Active
                            }
                        }
                },

                new User
                {
                    UserId = 2,
                    AssignedIncidents =
                        new List<Incident>()
                }
            };

        var incident =
            new Incident
            {
                IncidentId = 10
            };

        _officerRepositoryMock
            .Setup(x =>
                x.GetAllActiveOfficersAsync())
            .ReturnsAsync(officers);

        _incidentRepositoryMock
            .Setup(x =>
                x.GetByIdAsync(10))
            .ReturnsAsync(incident);

        // Act

        await _officerAssignmentService
            .AutoAssignOfficerAsync(10);

        // Assert

        Assert.That(
            incident.OfficerId,
            Is.EqualTo(2));
    }

    [Test]
    public void
    AutoAssignOfficerAsync_Should_Throw_NotFoundException_When_No_Active_Officers()
    {
        // Arrange

        _officerRepositoryMock
            .Setup(x =>
                x.GetAllActiveOfficersAsync())
            .ReturnsAsync(
                new List<User>());

        // Act + Assert

        Assert.ThrowsAsync<
            NotFoundException>(
            async () =>
                await _officerAssignmentService
                    .AutoAssignOfficerAsync(1));
    }
}
