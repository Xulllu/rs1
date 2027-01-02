using System;
using System.Collections.Generic;
using System.Text;

using Market.Domain.Common;

namespace Market.Domain.Entities.Events;

public sealed class EventCategoryEntity : BaseEntity
{
    public Guid PublicId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? IconName { get; set; }
    public bool IsEnabled { get; set; } = true;

    public static class Constraints
    {
        public const int NameMaxLength = 100;
        public const int SlugMaxLength = 120;
        public const int IconNameMaxLength = 60;
    }
}