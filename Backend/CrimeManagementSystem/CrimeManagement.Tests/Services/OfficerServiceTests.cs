using Moq;
using NUnit.Framework;
using CrimeManagement.Application.DTOs.Officer;
using CrimeManagement.Application.Exceptions;
using CrimeManagement.Application.Interfaces.Repositories;
using CrimeManagement.Application.Services.Officer;
using CrimeManagement.Core.Entities;

namespace CrimeManagement.Tests.Services;

[TestFixture]
public class OfficerServiceTests
{
    private Mock<IOfficerRepository>
        _officerRepositoryMock;

    private OfficerService
        _officerService;

    [SetUp]
    public void Setup()
    {
        _officerRepositoryMock =
            new Mock<IOfficerRepository>();

        _officerService =
            new OfficerService(
                _officerRepositoryMock.Object);
    }

    [Test]
    public async Task
    CreateOfficerAsync_Should_Create_Officer()
    {
        // Arrange

        var dto =
            new CreateOfficerDto
            {
                Name = "Officer Sarah",
                Email = "sarah@test.com",
                Password = "Officer@123",
                PhoneNumber = "9876543210",
                Address = "Chennai",
                DateOfBirth =
                    new DateTime(1995, 1, 1),
                AadhaarNumber =
                    "123456789012",
                PanNumber =
                    "ABCDE1234F"
            };

        // Act

        await _officerService
            .CreateOfficerAsync(dto);

        // Assert

        _officerRepositoryMock.Verify(
            x => x.AddAsync(
                It.IsAny<User>()),
            Times.Once);

        _officerRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Test]
    public async Task
    DeleteOfficerAsync_Should_SoftDelete_Officer()
    {
        // Arrange

        var officer =
            new User
            {
                UserId = 1,
                IsActive = true
            };

        _officerRepositoryMock
            .Setup(x =>
                x.GetByIdAsync(1))
            .ReturnsAsync(officer);

        // Act

        await _officerService
            .DeleteOfficerAsync(1);

        // Assert

        Assert.That(
            officer.IsActive,
            Is.False);

        _officerRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Test]
    public void
    DeleteOfficerAsync_Should_Throw_NotFoundException()
    {
        // Arrange

        _officerRepositoryMock
            .Setup(x =>
                x.GetByIdAsync(1))
            .ReturnsAsync(
                (User?)null);

        // Act + Assert

        Assert.ThrowsAsync<
            NotFoundException>(
            async () =>
                await _officerService
                    .DeleteOfficerAsync(1));
    }

    [Test]
    public void
    GetOfficerIncidentsAsync_Should_Throw_NotFoundException()
    {
        // Arrange

        _officerRepositoryMock
            .Setup(x =>
                x.GetOfficerWithIncidentsAsync(1))
            .ReturnsAsync(
                (User?)null);

        // Act + Assert

        Assert.ThrowsAsync<
            NotFoundException>(
            async () =>
                await _officerService
                    .GetOfficerIncidentsAsync(1));
    }
}