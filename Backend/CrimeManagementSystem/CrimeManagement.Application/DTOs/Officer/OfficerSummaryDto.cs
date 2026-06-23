using System;

namespace CrimeManagement.Application.DTOs.Officer;

public class OfficerSummaryDto
{
    public int OfficerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int ActiveCases { get; set; }
}