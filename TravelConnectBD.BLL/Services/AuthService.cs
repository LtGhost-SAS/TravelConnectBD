using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Entities;
using TravelConnectBD.DAL.Enums;
using TravelConnectBD.DAL.Interfaces;

namespace TravelConnectBD.BLL.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IValidator<RegisterRequestDto> _registerValidator;
    private readonly IValidator<LoginRequestDto> _loginValidator;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IPasswordHasher<User> passwordHasher,
        IValidator<RegisterRequestDto> registerValidator,
        IValidator<LoginRequestDto> loginValidator,
        IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _configuration = configuration;
    }

    public async Task<ServiceResult<AuthResponseDto>> RegisterAsync(
        RegisterRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _registerValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return ServiceResult<AuthResponseDto>.Fail(
                "Validation failed.",
                400,
                validation.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var emailExists = await _unitOfWork.Users.AnyAsync(
            u => u.Email.ToLower() == normalizedEmail,
            cancellationToken);

        if (emailExists)
        {
            return ServiceResult<AuthResponseDto>.Fail("An account with this email already exists.", 409);
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PhoneNumber = request.PhoneNumber?.Trim(),
            Role = request.AccountType,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        if (request.AccountType == UserRole.Tourist)
        {
            user.TouristProfile = new Tourist();
        }
        else if (request.AccountType == UserRole.TourGuide)
        {
            user.TourGuideProfile = new TourGuide
            {
                Experience = request.Experience ?? 0,
                Specialization = request.Specialization?.Trim(),
                ProfessionalDescription = request.ProfessionalDescription?.Trim(),
                VerificationStatus = VerificationStatus.Pending
            };
        }

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BuildAuthResponse(user, "Registration successful.", 201);
    }

    public async Task<ServiceResult<AuthResponseDto>> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _loginValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return ServiceResult<AuthResponseDto>.Fail(
                "Validation failed.",
                400,
                validation.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _unitOfWork.Users.Query()
            .Include(u => u.TourGuideProfile)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);

        if (user is null)
        {
            return ServiceResult<AuthResponseDto>.Fail("Invalid email or password.", 401);
        }

        if (!user.IsActive)
        {
            return ServiceResult<AuthResponseDto>.Fail("This account has been deactivated.", 403);
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            return ServiceResult<AuthResponseDto>.Fail("Invalid email or password.", 401);
        }

        return BuildAuthResponse(user, "Login successful.", 200);
    }

    public async Task<ServiceResult<UserSummaryDto>> GetCurrentUserAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.Query()
            .AsNoTracking()
            .Include(u => u.TourGuideProfile)
            .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

        if (user is null)
        {
            return ServiceResult<UserSummaryDto>.Fail("User not found.", 404);
        }

        return ServiceResult<UserSummaryDto>.Ok(_mapper.Map<UserSummaryDto>(user));
    }

    private ServiceResult<AuthResponseDto> BuildAuthResponse(User user, string message, int statusCode)
    {
        var jwtKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key is not configured.");
        var issuer = _configuration["Jwt:Issuer"] ?? "TravelConnectBD.API";
        var audience = _configuration["Jwt:Audience"] ?? "TravelConnectBD.Web";
        var expiryMinutes = int.TryParse(_configuration["Jwt:ExpiryMinutes"], out var mins) ? mins : 1440;

        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

        var response = new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = _mapper.Map<UserSummaryDto>(user)
        };

        return ServiceResult<AuthResponseDto>.Ok(response, message, statusCode);
    }
}
