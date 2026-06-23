using System;
using System.Collections.Generic;
using CrimeManagement.Core.Enums;
using System.Text;

namespace CrimeManagement.Core.Entities
{
    public class Incident
    {
        public int IncidentId { get; set; }

        public string IncidentNumber { get; set; } = string.Empty;

        public int UserId { get; set; }

        public int? OfficerId { get; set; }

        public int IncidentTypeId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? EvidenceImagePath { get; set; }

        public IncidentStatus Status { get; set; }

        public DateTime IncidentDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;

        public User? Officer { get; set; }

        public IncidentType IncidentType { get; set; } = null!;

    }
}
