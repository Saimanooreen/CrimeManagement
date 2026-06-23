using System;

using CrimeManagement.Application.DTOs.Auth;

namespace CrimeManagement.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterUserDto dto);

    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}