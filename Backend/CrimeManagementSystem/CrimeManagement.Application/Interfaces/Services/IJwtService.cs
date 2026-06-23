using System;
using CrimeManagement.Core.Entities;

namespace CrimeManagement.Application.Interfaces.Services;

public interface IJwtService
{
    string GenerateToken(User user);
}
