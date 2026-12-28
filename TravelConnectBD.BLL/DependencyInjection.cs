using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.BLL.Mapping;
using TravelConnectBD.BLL.Services;
using TravelConnectBD.BLL.Validators;
using TravelConnectBD.DAL.Entities;
using TravelConnectBD.DAL.Interfaces;
using TravelConnectBD.DAL.Repositories;

namespace TravelConnectBD.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

        services.AddScoped<IValidator<RegisterRequestDto>, RegisterRequestValidator>();
        services.AddScoped<IValidator<LoginRequestDto>, LoginRequestValidator>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<ISocialService, SocialService>();
        services.AddScoped<IGroupService, GroupService>();
        services.AddScoped<ITourService, TourService>();
        services.AddScoped<IDiscoveryService, DiscoveryService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IFriendAndChatService, FriendAndChatService>();

        return services;
    }
}
