using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelListing.Api.Domain.Configurations;

public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.Property(hotel => hotel.PerNightRate)
            .HasPrecision(18, 2);

        builder.HasData(
            new Hotel
            {
                Id = 1,
                Name = "Maple Leaf Hotel",
                Address = "100 King Street, Toronto",
                Rating = 4.5,
                PerNightRate = 189.00m,
                CountryId = 1
            },
            new Hotel
            {
                Id = 2,
                Name = "Sakura Garden Hotel",
                Address = "2-1-1 Shibuya, Tokyo",
                Rating = 4.8,
                PerNightRate = 245.00m,
                CountryId = 2
            },
            new Hotel
            {
                Id = 3,
                Name = "Harborview Inn",
                Address = "50 Market Street, San Francisco",
                Rating = 4.2,
                PerNightRate = 210.00m,
                CountryId = 3
            });
    }
}
