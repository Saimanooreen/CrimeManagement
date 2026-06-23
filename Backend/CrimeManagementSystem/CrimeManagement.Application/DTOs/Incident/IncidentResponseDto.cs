using System;
namespace CrimeManagement.Application.DTOs.Incident;

public class IncidentResponseDto
{
    public int IncidentId { get; set; }

    public string IncidentNumber { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}