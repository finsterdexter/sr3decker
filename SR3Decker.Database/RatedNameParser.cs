using System.Text.RegularExpressions;

namespace SR3Decker.Database;

/// <summary>
/// sr3gen's <c>decks</c> table names program and IC rows as "Name Rating [N]".
/// This parser splits that into the base name and rating.
/// </summary>
internal static class RatedNameParser
{
    private static readonly Regex Pattern = new(
        @"^(?<name>.+?)\s+Rating\s+\[(?<rating>\d+)\]\s*$",
        RegexOptions.Compiled);

    public static (string BaseName, int Rating) Parse(string raw)
    {
        var match = Pattern.Match(raw);
        if (match.Success)
        {
            return (
                match.Groups["name"].Value.Trim(),
                int.Parse(match.Groups["rating"].Value));
        }
        return (raw.Trim(), 0);
    }
}
