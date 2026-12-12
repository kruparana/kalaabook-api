using Hangfire;
using KalaaBook.Application.Admin.Interfaces;
using KalaaBook.Application.Auth.Interfaces;
using KalaaBook.Application.Bookings.Interfaces;
using KalaaBook.Application.Catalog.Interfaces;
using KalaaBook.Application.Reports.Interfaces;
using KalaaBook.Infrastructure.Admin;
using KalaaBook.Infrastructure.Auth;
using KalaaBook.Infrastructure.Bookings;
using KalaaBook.Infrastructure.Catalog;
using KalaaBook.Infrastructure.Reports;
using KalaaBook.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace KalaaBook.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                sql.EnableRetryOnFailure(maxRetryCount: 3);
            }));

        services.AddHangfire(config =>
        {
            config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(connectionString);
        });

        services.AddHangfireServer();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<Msg91Options>(configuration.GetSection(Msg91Options.SectionName));
        services.Configure<RazorpayOptions>(configuration.GetSection(RazorpayOptions.SectionName));

        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IArtistManagementService, ArtistManagementService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<IPortfolioService, PortfolioService>();
        services.AddScoped<IReportService, ReportService>();

        if (environment.IsDevelopment())
        {
            services.AddScoped<ISmsSender, ConsoleSmsSender>();
            services.AddScoped<IRazorpayClient, FakeRazorpayClient>();
        }
        else
        {
            services.AddHttpClient<ISmsSender, Msg91SmsSender>((sp, client) =>
            {
                var baseUrl = configuration[$"{Msg91Options.SectionName}:BaseUrl"] ?? "https://control.msg91.com/api/v5/";
                client.BaseAddress = new Uri(baseUrl);
            });
            services.AddHttpClient<IRazorpayClient, RazorpayClient>((sp, client) =>
            {
                var baseUrl = configuration[$"{RazorpayOptions.SectionName}:BaseUrl"] ?? "https://api.razorpay.com/v1/";
                client.BaseAddress = new Uri(baseUrl);
            });
        }

        return services;
    }
}
