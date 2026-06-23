using System;
using System.Collections.Generic;
using System.Text;

namespace CrimeManagement.Core.Entities
{
    public class OfficerAssignment
    {
        public int OfficerAssignmentId { get; set; }

        public int IncidentId { get; set; }

        public int OfficerId { get; set; }

        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;

        public Incident Incident { get; set; } = null!;

        public User Officer { get; set; } = null!;
    }

}
