using System;
using System.Collections.Generic;
using System.Text;

namespace CrimeManagement.Core.Entities
{
    public class IncidentType
    {
        public int IncidentTypeId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public ICollection<Incident> Incidents { get; set; } = new List<Incident>();
    }
}
