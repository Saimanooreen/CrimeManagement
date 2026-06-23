using System;
namespace CrimeManagement.Application.DTOs.Officer;

public class OfficerIncidentDto
{
    public int IncidentId { get; set; }

    public string IncidentNumber { get; set; }
        = string.Empty;

    public string Title { get; set; }
        = string.Empty;

    public string Status { get; set; }
        = string.Empty;
}
