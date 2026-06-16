using System.Text;
using Graduation.Application.Common.Interfaces;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Infrastructure.Identity;
using Graduation.Infrastructure.Persistence;
using Graduation.Infrastructure.Persistence.Seeding;
using Graduation.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Graduation.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        // Временно SQLite. Для перехода на MySQL заменить на UseMySql(connectionString, ServerVersion.AutoDetect(...))
        // и подключить пакет Pomelo.EntityFrameworkCore.MySql.
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        // Identity — хранение пользователей и ролей.
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // JWT Bearer аутентификация.
        var jwtKey = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key not found in configuration.");

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                };
            });

        services.AddAuthorization();

        // Application Services
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<ISiteService, SiteService>();
        services.AddScoped<INomenclatureService, NomenclatureService>();
        services.AddScoped<IMaintenanceKindService, MaintenanceKindService>();
        services.AddScoped<IScheduledMaintenanceService, ScheduledMaintenanceService>();
        services.AddScoped<IUnplannedRepairService, UnplannedRepairService>();
        services.AddScoped<IJournalEntryService, JournalEntryService>();
        services.AddScoped<IPartReplacementService, PartReplacementService>();
        services.AddScoped<ISaleService, SaleService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IAlertService, AlertService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<ICabinetService, CabinetService>();

        return services;
    }

    /// <summary>
    /// Применяет миграции и выполняет начальный сидинг (роли, администратор).
    /// Вызывать после Build(), до Run().
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        // TODO: Fix ensure deleted to tables with data
        
        // await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
        await IdentitySeeder.SeedAsync(scope.ServiceProvider);
        await MaintenanceKindSeeder.SeedAsync(scope.ServiceProvider);
        await TestDataSeeder.SeedAsync(scope.ServiceProvider);
    }
}
