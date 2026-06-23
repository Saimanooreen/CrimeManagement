using System;
using Moq;
using NUnit.Framework;
using CrimeManagement.Application.DTOs.Incident;
using CrimeManagement.Application.Interfaces.Repositories;
using CrimeManagement.Application.Interfaces.Services;
using CrimeManagement.Application.Services.Incident;

namespace CrimeManagement.Tests.Services;

[TestFixture]
public class IncidentServiceTests
{
    private Mock<IIncidentRepository>
        _incidentRepositoryMock;

    private Mock<IEmailService>
        _emailServiceMock;

    private IncidentService
        _incidentService;

    [SetUp]
    public void Setup()
    {
        _incidentRepositoryMock =
            new Mock<IIncidentRepository>();

        _emailServiceMock =
            new Mock<IEmailService>();

        _incidentService =
            new IncidentService(
                _incidentRepositoryMock.Object,
                _emailServiceMock.Object);
    }

    [Test]
    public async Task
    CreateIncidentAsync_Should_Create_Incident()
    {
        // Arrange

        var dto =
            new CreateIncidentDto
            {
                IncidentTypeId = 1,
                Title = "Laptop Theft",
                Description = "Laptop stolen",
                IncidentDate =
                    DateTime.UtcNow
            };

        // Act

        var result =
            await _incidentService
                .CreateIncidentAsync(
                    1,
                    dto);

        // Assert

        Assert.That(
            result,
            Is.Not.Null);

        Assert.That(
            result.Title,
            Is.EqualTo(
                dto.Title));

        _incidentRepositoryMock.Verify(
            x => x.AddAsync(
                It.IsAny<
                    CrimeManagement.Core.Entities.Incident>()),
            Times.Once);

        _incidentRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }
    [Test]
    public async Task
VerifyIncidentAsync_Should_Verify_Incident()
    {
        // Arrange

        var incident =
            new CrimeManagement.Core.Entities.Incident
            {
                IncidentId = 1,
                Title = "Laptop Theft",
                User =
                    new CrimeManagement.Core.Entities.User
                    {
                        Email = "test@gmail.com"
                    }
            };

        _incidentRepositoryMock
            .Setup(x =>
                x.GetByIdAsync(1))
            .ReturnsAsync(incident);

        // Act

        await _incidentService
            .VerifyIncidentAsync(1);

        // Assert

        Assert.That(
            incident.Status,
            Is.EqualTo(
                CrimeManagement.Core.Enums
                    .IncidentStatus.Verified));

        _incidentRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);

        _emailServiceMock.Verify(
            x => x.SendEmailAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Once);
    }
    [Test]
    public void
VerifyIncidentAsync_Should_Throw_NotFoundException()
    {
        // Arrange

        _incidentRepositoryMock
            .Setup(x =>
                x.GetByIdAsync(1))
            .ReturnsAsync(
                (CrimeManagement.Core.Entities.Incident?)null);

        // Act + Assert

        Assert.ThrowsAsync<
            CrimeManagement.Application.Exceptions
                .NotFoundException>(
            async () =>
                await _incidentService
                    .VerifyIncidentAsync(1));
    }
}