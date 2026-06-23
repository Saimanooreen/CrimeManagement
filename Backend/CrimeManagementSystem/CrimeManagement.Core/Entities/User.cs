using CrimeManagement.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CrimeManagement.Core.Entities
{
    public class User
    {
        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public int Age { get; set; }

        public string AadhaarNumber { get; set; } = string.Empty;

        public string PanNumber { get; set; } = string.Empty;

        public string? ProfilePictureUrl { get; set; }

        public UserRole Role { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
        public ICollection<Incident> ReportedIncidents { get; set; } = new List<Incident>();

        public ICollection<Incident> AssignedIncidents { get; set; } = new List<Incident>();

        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
