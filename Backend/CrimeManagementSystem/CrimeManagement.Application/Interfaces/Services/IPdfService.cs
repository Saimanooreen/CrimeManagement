using System;
namespace CrimeManagement.Application.Interfaces.Services;

public interface IPdfService
{
    byte[] GenerateIncidentReport(
        string incidentNumber,
        string title,
        string description,
        string status);
}