using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Market.Application.Common;

public static partial class SlugGenerator
{
    public static string Generate(string input, int maxLength = 120)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;
        //supports Bosnian/Croatian/Serbian charavters like č, ć, đ, š, ž and converts them to c, c, d, s, z respectively
        //strips puncuation into clean separated lowercase URLs
        var normalized = input.Trim().ToLowerInvariant()
            .Replace("đ", "d")
            .Replace("č", "c")
            .Replace("ć", "c")
            .Replace("š", "s")
            .Replace("ž", "z");

        var decomposed = normalized.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (var ch in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }

        var slug = NonAlphanumericRegex().Replace(sb.ToString(), "-").Trim('-');
        if (slug.Length > maxLength)
            slug = slug[..maxLength].TrimEnd('-');

        return slug;
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumericRegex();
}