using System;
using System.Collections.Generic;
using System.Text;

using Market.Domain.Common;

namespace Market.Domain.Entities.Events;

public sealed class TagEntity : BaseEntity
{
    public Guid PublicId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    public static class Constraints
    {
        public const int NameMaxLength = 60;
        public const int SlugMaxLength = 80;
    }
}