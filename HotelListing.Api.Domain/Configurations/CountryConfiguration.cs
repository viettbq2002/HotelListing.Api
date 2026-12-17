using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelListing.Api.Domain.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.HasData(
            new Country { CountryId = 1, Name = "Canada", ShortName = "CA" },
            new Country { CountryId = 2, Name = "Japan", ShortName = "JP" },
            new Country { CountryId = 3, Name = "United States", ShortName = "US" });
    }
}
