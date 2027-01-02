using Market.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Entities.Geography
{
    public sealed class CityEntity : BaseEntity
    {
        public Guid PublicId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CountryCode { get; set; } = "BA";
        public bool IsEnabled { get; set; } = true;

        public ICollection<VenueEntity> Venues { get; private set; } = new List<VenueEntity>();

        public static class Constraints
        {
            public const int NameMaxLength = 100;
            public const int CountryCodeLength = 2;
        }
    }
}