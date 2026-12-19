using System;
using System.Collections.Generic;
using System.Text;
using Market.Domain.Common;

namespace Market.Domain.Entities.Geography;

public sealed class VenueEntity : BaseEntity
{
    public Guid PublicId { get; set; } = Guid.NewGuid();
    public int CityId { get; set; }
    public CityEntity? City { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public bool IsEnabled { get; set; } = true;

    public static class Constraints
    {
        public const int NameMaxLength = 150;
        public const int AddressMaxLength = 250;
    }
}