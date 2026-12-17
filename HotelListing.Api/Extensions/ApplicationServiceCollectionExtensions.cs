using HotelListing.Api.Application.Contracts;
using HotelListing.Api.Application.MappingProfiles;
using HotelListing.Api.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HotelListing.Api.Extensions;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddHotelListingApplicationServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICountriesService, CountriesService>();
        services.AddScoped<IHotelsService, HotelsService>();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IApiKeyValidatorService, ApiKeyValidatorService>();
        services.AddAutoMapper(cfg => { }, typeof(HotelMappingProfile).Assembly);

        return services;
    }
}
