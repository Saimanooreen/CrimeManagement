using CrimeManagement.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CrimeManagement.Core.Entities
{
    public class IncidentStatusHistory
    {
        public int IncidentStatusHistoryId { get; set; }

        public int IncidentId { get; set; }

        public IncidentStatus Status { get; set; }

        public string Remarks { get; set; } = string.Empty;

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        public Incident Incident { get; set; } = null!;
    }
}
