using System;
using BCrypt.Net;
using CrimeManagement.Application.DTOs.Auth;
using CrimeManagement.Application.Interfaces.Repositories;
using CrimeManagement.Application.Interfaces.Services;
using CrimeManagement.Core.Entities;
using CrimeManagement.Core.Enums;


namespace CrimeManagement.Application.Services.Auth;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public AuthService(
        IUserRepository userRepository,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterUserDto dto)
    {
        var existingUser =
            await _userRepository.GetByEmailAsync(dto.Email);

        if (existingUser != null)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Email already exists"
            };
        }

        var age =
    DateTime.Today.Year - dto.DateOfBirth.Year;

        if (dto.DateOfBirth.Date >
            DateTime.Today.AddYears(-age))
        {
            age--;
        }

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            DateOfBirth = dto.DateOfBirth,
            Age = age,
            AadhaarNumber = dto.AadhaarNumber,
            PanNumber = dto.PanNumber,
            Role = UserRole.User,
            IsActive = true
        };

        await _userRepository.AddAsync(user);

        await _userRepository.SaveChangesAsync();

        return new AuthResponseDto
        {
            IsSuccess = true,
            Message = "Registration successful",
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user =
     await _userRepository.GetByEmailAsync(dto.Email);

        if (user == null)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Invalid email or password"
            };
        }

        var isValidPassword =
            BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

        if (!isValidPassword)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Invalid email or password"
            };
        }

        var token = _jwtService.GenerateToken(user);

        return new AuthResponseDto
        {
            IsSuccess = true,
            Message = "Login successful",
            Token = token,
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }
}