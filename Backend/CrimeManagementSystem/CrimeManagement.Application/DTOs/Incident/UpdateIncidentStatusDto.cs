using System;
namespace CrimeManagement.Application.DTOs.Incident;

public class UpdateIncidentStatusDto
{
    public int IncidentId { get; set; }

    public string Status { get; set; } = string.Empty;
}
