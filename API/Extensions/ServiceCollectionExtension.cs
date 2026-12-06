using Business;
using Business._Artifacts;
using Business.Burns;
using Business.Characters;
using Business.Characters.Inventory;
using Business.Equipments;
using Business.Hubs;
using Business.NPCs;
using Business.Protections;
using Business.Rooms;
using Business.Users;
using Business.Vehicles;
using Business.Weapons;
using DataAccessLayer;
using Domain.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

        services.AddScoped<IArtifactService, ArtifactService>();
        services.AddScoped<IAttributeService, AttributeService>();
        services.AddScoped<IBackgroundService, Business.Characters.BackgroundService>();
        services.AddScoped<IBaseNPCService, BaseNPCService>();
        services.AddScoped<IBurnService, BurnService>();
        services.AddScoped<ICharacterArtifactService, CharacterArtifactService>();
        services.AddScoped<ICharacterService, CharacterService>();
        services.AddScoped<ICharacterAttributeService, CharacterAttributeService>();
        services.AddScoped<ICharacterBackgroundService, CharacterBackgroundService>();
        services.AddScoped<ICharacterBurnService, CharacterBurnService>();
        services.AddScoped<ICharacterEquipmentService, CharacterEquipmentService>();
        services.AddScoped<ICharacterPotentialService, CharacterPotentialService>();
        services.AddScoped<ICharacterProtectionService, CharacterProtectionService>();
        services.AddScoped<ICharacterSavedDiceRollService, CharacterSavedDiceRollService>();
        services.AddScoped<ICharacterSkillService, CharacterSkillService>();
        services.AddScoped<ICharacterVehicleService, CharacterVehicleService>();
        services.AddScoped<ICharacterWeaponService, CharacterWeaponService>();
        services.AddScoped<IConceptService, ConceptService>();
        services.AddScoped<ICultService, CultService>();
        services.AddScoped<ICultureService, CultureService>();
        services.AddScoped<IEquipmentService, EquipmentService>();
        services.AddScoped<IEquipmentTypeService, EquipmentTypeService>();
        services.AddScoped<INPCService, NPCService>();
        services.AddScoped<IPotentialService, PotentialService>();
        services.AddScoped<IPotentialPrerequisiteService, PotentialPrerequisiteService>();
        services.AddScoped<IProtectionService, ProtectionService>();
        services.AddScoped<IRankService, RankService>();
        services.AddScoped<IRankPrerequisiteService, RankPrerequisiteService>();
        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IRoomMapService, RoomMapService>();
        services.AddScoped<IRoomBroadcastService, RoomBroadcastService>();
        services.AddScoped<IRoomMapBroadcastService, RoomMapBroadcastService>();
        services.AddScoped<IRoomCultRelationshipService, RoomCultRelationshipService>();
        services.AddScoped<IRoomChatMessageService, RoomChatMessageService>();
        services.AddScoped<ISkillService, SkillService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<IVehicleTypeService, VehicleTypeService>();
        services.AddScoped<IWeaponService, WeaponService>();
        services.AddScoped<IWeaponTypeService, WeaponTypeService>();
        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services, WebApplicationBuilder builder)
    {
        services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        var jwtKey = builder.Configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
            throw new InvalidOperationException("JWT signing key must be configured and at least 32 bytes long.");

        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
        if (allowedOrigins is not { Length: > 0 })
            throw new InvalidOperationException("At least one CORS origin must be configured in 'Cors:AllowedOrigins'.");

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));
        builder.Services.AddIdentity<ApplicationUser, Role>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();
        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                NameClaimType = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"
            };
        });

        builder.Services.AddAuthorization();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddSignalR();
        services.AddCors(options =>
        {
            options.AddPolicy("AllowFront", policy =>
            {
                policy.WithOrigins(allowedOrigins)
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            });
        });


        return services;
    }

    public static async Task SeedRolesAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
        string[] roles = [Role.Admin, Role.GameMaster, Role.Player];

        foreach (var roleName in roles)
        {
            if (await roleManager.RoleExistsAsync(roleName))
                continue;

            var result = await roleManager.CreateAsync(new Role { Name = roleName });
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Unable to create the '{roleName}' role: {errors}");
            }
        }
    }
}
