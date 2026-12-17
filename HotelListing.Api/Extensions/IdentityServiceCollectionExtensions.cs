using HotelListing.Api.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace HotelListing.Api.Extensions;

public static class IdentityServiceCollectionExtensions
{
    public static IServiceCollection AddHotelListingIdentity(this IServiceCollection services)
    {
        services.AddIdentityApiEndpoints<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<HotelListingDbContext>();

        return services;
    }
}
