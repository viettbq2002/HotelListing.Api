using HotelListing.Api.Domain;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HotelListing.Api.Extensions;

public static class DatabaseServiceCollectionExtensions
{
    public static IServiceCollection AddHotelListingDatabase(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        var connectionString = configuration.GetConnectionString("HotelListingDbConnectionString")
            ?? throw new InvalidOperationException("Connection string 'HotelListingDbConnectionString' is not configured.");

        services.AddDbContextPool<HotelListingDbContext>(options =>
        {
            options.UseNpgsql(connectionString, postgresOptions =>
            {
                postgresOptions.CommandTimeout(30);
                postgresOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorCodesToAdd: null);
            });

            if (environment.IsDevelopment())
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            }
        }, poolSize: 128);

        return services;
    }
}
