using System;
using System.Collections.Generic;
using System.Text;

namespace CrimeManagement.Core.Entities
{
    public class RefreshToken
    {
        public int RefreshTokenId { get; set; }

        public int UserId { get; set; }

        public string Token { get; set; } = string.Empty;

        public DateTime ExpiryDate { get; set; }

        public bool IsRevoked { get; set; }

        public User User { get; set; } = null!;
    }
}
