using System;

using System.ComponentModel.DataAnnotations;

namespace CrimeManagement.Application.DTOs.Incident;

public class CreateIncidentDto
{
    [Required]
    public int IncidentTypeId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime IncidentDate { get; set; }
}