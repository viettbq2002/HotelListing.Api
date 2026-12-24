#!/usr/bin/env bash

read -r -s -p 'DB password: ' DB_PASSWORD
printf '\n'

export ConnectionStrings__HotelListingDbConnectionString="Host=127.0.0.1;Port=5432;Database=HotelListingDb;Username=postgres;Password=${DB_PASSWORD}"

dotnet ef database update \
  --project HotelListing.Api.Domain \
  --startup-project HotelListing.Api \
  --context HotelListingDbContext \
  -- --environment Docker
RESULT=$?

unset ConnectionStrings__HotelListingDbConnectionString DB_PASSWORD
exit "$RESULT"