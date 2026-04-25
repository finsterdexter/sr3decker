using System.Text.Json;
using SR3Decker.Data.Decker;
using SR3Decker.Database.Decks;
using SR3Decker.Database.Programs;
using Program = SR3Decker.Data.Programs.Program;

namespace SR3Decker.Avalonia.Services.Sr3GenImport;

/// <summary>
/// Parses sr3gen's JSON character save loosely with <see cref="JsonDocument"/> — no compile-time
/// dependency on sr3gen types. Extracts the decker name, Computer skill, Intelligence, Reaction,
/// chosen cyberdeck (by name), and loaded programs (by name + rating), then resolves the deck +
/// programs against sr3decker's repositories.
/// </summary>
public sealed class Sr3GenImportService : ISr3GenImportService
{
    private readonly CyberdeckRepository _cyberdecks;
    private readonly ProgramRepository _programs;

    public Sr3GenImportService(CyberdeckRepository cyberdecks, ProgramRepository programs)
    {
        _cyberdecks = cyberdecks;
        _programs = programs;
    }

    public async Task<Sr3GenImportResult> ImportAsync(string filePath, CancellationToken ct = default)
    {
        var warnings = new List<string>();

        await using var stream = File.OpenRead(filePath);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

        var root = doc.RootElement;
        var character = TryGet(root, "Character");
        if (character is null)
        {
            return new Sr3GenImportResult
            {
                Warnings = new[] { "Save file has no 'Character' root — not an sr3gen save?" },
            };
        }

        var playerName = TryGetString(character.Value, "PlayerName") ?? "Imported Decker";
        var intelligence = TryReadAttribute(character.Value, "Intelligence") ?? 3;
        var reaction = TryReadAttribute(character.Value, "Reaction") ?? (intelligence + 1) / 2;
        var computerSkill = TryReadSkillRating(character.Value, "Computer") ?? 3;

        // Gear: pick the first cyberdeck; collect program entries.
        string? deckName = null;
        var programEntries = new List<(string Name, int Rating)>();

        var gear = TryGet(character.Value, "Gear");
        if (gear is { } gearObj && gearObj.ValueKind == JsonValueKind.Object)
        {
            foreach (var entry in gearObj.EnumerateObject())
            {
                if (entry.Name.StartsWith("$", StringComparison.Ordinal)) continue;
                if (entry.Value.ValueKind != JsonValueKind.Object) continue;

                var name = TryGetString(entry.Value, "Name");
                if (string.IsNullOrEmpty(name)) continue;

                var categoryTree = TryGetCategoryTree(entry.Value);
                var topCategory = categoryTree.FirstOrDefault();

                if (topCategory == "Cyberdecks")
                {
                    deckName ??= name;
                }
                else if (topCategory == "Programs")
                {
                    var rating = TryGetInt(entry.Value, "Rating") ?? 1;
                    programEntries.Add((StripRatingSuffix(name), rating));
                }
            }
        }

        var deck = deckName is null ? null : _cyberdecks.GetByName(deckName);
        if (deckName is not null && deck is null)
        {
            warnings.Add($"Cyberdeck '{deckName}' not found in sr3decker's deck catalog.");
        }
        deck ??= _cyberdecks.All.FirstOrDefault();
        if (deck is null)
        {
            return new Sr3GenImportResult
            {
                Warnings = warnings.Append("No cyberdecks available in the catalog.").ToArray(),
            };
        }

        var loadedPrograms = new List<Program>();
        foreach (var (name, rating) in programEntries)
        {
            var program = _programs.GetByNameAndRating(name, rating)
                ?? _programs.ByName(name).OrderBy(p => Math.Abs(p.Rating - rating)).FirstOrDefault();
            if (program is null)
            {
                warnings.Add($"Program '{name}' rating {rating} not found in the catalog.");
                continue;
            }
            loadedPrograms.Add(program);
        }

        var decker = new Decker
        {
            Name = playerName,
            ComputerSkill = computerSkill,
            Intelligence = intelligence,
            Reaction = reaction,
            Willpower = 6,
            KarmaPoolMax = 1,
            CombatPoolMax = (computerSkill + reaction) / 2,
            Cyberdeck = deck,
            LoadedPrograms = loadedPrograms,
        };

        return new Sr3GenImportResult { Decker = decker, Warnings = warnings };
    }

    private static JsonElement? TryGet(JsonElement obj, string propertyName) =>
        obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(propertyName, out var v) ? v : null;

    private static string? TryGetString(JsonElement obj, string propertyName) =>
        TryGet(obj, propertyName)?.GetString();

    private static int? TryGetInt(JsonElement obj, string propertyName)
    {
        var prop = TryGet(obj, propertyName);
        if (prop is null) return null;
        return prop.Value.ValueKind switch
        {
            JsonValueKind.Number when prop.Value.TryGetInt32(out var v) => v,
            JsonValueKind.String when int.TryParse(prop.Value.GetString(), out var v) => v,
            _ => null,
        };
    }

    private static int? TryReadAttribute(JsonElement character, string attributeName)
    {
        // sr3gen: Character.Attributes is a Dict<AttributeName, Attribute>, JSON-keyed by enum value.
        // Each Attribute has BaseValue + ImprovedValue — prefer improved if present.
        var attrs = TryGet(character, "Attributes");
        if (attrs is null || attrs.Value.ValueKind != JsonValueKind.Object) return null;
        var attr = TryGet(attrs.Value, attributeName);
        if (attr is null) return null;
        return TryGetInt(attr.Value, "ImprovedValue") ?? TryGetInt(attr.Value, "BaseValue");
    }

    private static int? TryReadSkillRating(JsonElement character, string skillName)
    {
        var active = TryGet(character, "ActiveSkills");
        if (active is null || active.Value.ValueKind != JsonValueKind.Object) return null;
        var skill = TryGet(active.Value, skillName);
        if (skill is null) return null;
        return TryGetInt(skill.Value, "Rating") ?? TryGetInt(skill.Value, "BaseRating");
    }

    private static IReadOnlyList<string> TryGetCategoryTree(JsonElement item)
    {
        var tree = TryGet(item, "CategoryTree");
        if (tree is null) return Array.Empty<string>();

        if (tree.Value.ValueKind == JsonValueKind.Array)
        {
            return tree.Value.EnumerateArray()
                .Select(e => e.GetString() ?? "")
                .Where(s => s.Length > 0)
                .ToList();
        }
        // ReferenceHandler.Preserve wraps arrays as { "$id": "...", "$values": [...] }.
        if (tree.Value.ValueKind == JsonValueKind.Object)
        {
            var values = TryGet(tree.Value, "$values");
            if (values is { } v && v.ValueKind == JsonValueKind.Array)
            {
                return v.EnumerateArray().Select(e => e.GetString() ?? "")
                    .Where(s => s.Length > 0).ToList();
            }
        }
        return Array.Empty<string>();
    }

    private static string StripRatingSuffix(string name)
    {
        // sr3gen's program entries may appear as "Analyze Rating [5]" or just "Analyze" — normalize to base.
        var idx = name.IndexOf(" Rating [", StringComparison.Ordinal);
        return idx > 0 ? name[..idx].Trim() : name.Trim();
    }
}
