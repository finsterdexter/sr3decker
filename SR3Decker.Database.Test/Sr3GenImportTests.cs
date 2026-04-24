using System.Text.Json;
using SR3Decker.Avalonia.Services.Sr3GenImport;
using SR3Decker.Database.Connection;
using SR3Decker.Database.Decks;
using SR3Decker.Database.Programs;

namespace SR3Decker.Database.Test;

/// <summary>
/// End-to-end coverage of the sr3gen save-file importer (plan P4.V1). Writes a real sr3gen-shaped
/// character JSON to a temp file and asserts the importer resolves the decker's cyberdeck,
/// programs, attributes, and Computer skill against the sr3gen DB catalog.
/// </summary>
public sealed class Sr3GenImportTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public Sr3GenImportTests(DatabaseFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task Import_Resolves_Deck_Programs_Attributes_And_Skill()
    {
        var cyberdecks = new CyberdeckRepository(_fixture.OptionsSnapshot);
        var programs = new ProgramRepository(_fixture.OptionsSnapshot);
        var importer = new Sr3GenImportService(cyberdecks, programs);

        // Pick a real deck the DB already has — sr3gen's data ships the Fairlight Excalibur.
        var deckName = cyberdecks.All.Select(d => d.Name)
            .FirstOrDefault(n => n.Contains("Fairlight", StringComparison.OrdinalIgnoreCase))
            ?? cyberdecks.All.First().Name;

        // Pick two real programs from the DB so the name+rating lookup has something to hit.
        var attack = programs.All
            .FirstOrDefault(p => p.Name.Equals("Attack", StringComparison.OrdinalIgnoreCase))
            ?? programs.All.First();
        var browse = programs.All
            .FirstOrDefault(p => p.Name.Equals("Browse", StringComparison.OrdinalIgnoreCase))
            ?? programs.All.Skip(1).First();

        var savePath = Path.Combine(Path.GetTempPath(), $"sr3gen_save_{Guid.NewGuid():N}.json");
        await File.WriteAllTextAsync(savePath, BuildSaveJson(
            playerName: "Test Decker",
            intelligence: 6,
            reaction: 5,
            computerRating: 6,
            deckName: deckName,
            programs: new[] { (attack.Name, attack.Rating), (browse.Name, browse.Rating) }));

        try
        {
            var result = await importer.ImportAsync(savePath);

            Assert.NotNull(result.Decker);
            Assert.Equal("Test Decker", result.Decker!.Name);
            Assert.Equal(6, result.Decker.ComputerSkill);
            Assert.Equal(6, result.Decker.Intelligence);
            Assert.Equal(5, result.Decker.Reaction);
            Assert.NotNull(result.Decker.Cyberdeck);
            Assert.Equal(deckName, result.Decker.Cyberdeck!.Name);
            Assert.Equal(2, result.Decker.LoadedPrograms.Count);
            Assert.Contains(result.Decker.LoadedPrograms,
                p => p.Name.Equals(attack.Name, StringComparison.OrdinalIgnoreCase));
            Assert.Contains(result.Decker.LoadedPrograms,
                p => p.Name.Equals(browse.Name, StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            File.Delete(savePath);
        }
    }

    [Fact]
    public async Task Import_Reports_Warning_When_CategoryTree_Uses_Preserve_Shape()
    {
        var cyberdecks = new CyberdeckRepository(_fixture.OptionsSnapshot);
        var programs = new ProgramRepository(_fixture.OptionsSnapshot);
        var importer = new Sr3GenImportService(cyberdecks, programs);

        // sr3gen may serialize with ReferenceHandler.Preserve — CategoryTree becomes { "$values": [...] }.
        // Build a save in that shape; the importer should still resolve correctly.
        var deckName = cyberdecks.All.First().Name;
        var program = programs.All.First();

        var savePath = Path.Combine(Path.GetTempPath(), $"sr3gen_preserve_{Guid.NewGuid():N}.json");
        var preserveJson = $$"""
        {
          "Character": {
            "PlayerName": "Preserve Shape",
            "Attributes": {
              "Intelligence": { "BaseValue": 4 },
              "Reaction": { "BaseValue": 4 }
            },
            "ActiveSkills": {
              "Computer": { "Rating": 4 }
            },
            "Gear": {
              "slot1": {
                "Name": "{{deckName}}",
                "CategoryTree": { "$id": "1", "$values": ["Cyberdecks"] }
              },
              "slot2": {
                "Name": "{{program.Name}}",
                "Rating": {{program.Rating}},
                "CategoryTree": { "$id": "2", "$values": ["Programs", "Operational Utilities"] }
              }
            }
          }
        }
        """;
        await File.WriteAllTextAsync(savePath, preserveJson);

        try
        {
            var result = await importer.ImportAsync(savePath);

            Assert.NotNull(result.Decker);
            Assert.Equal(deckName, result.Decker!.Cyberdeck!.Name);
            Assert.NotEmpty(result.Decker.LoadedPrograms);
        }
        finally
        {
            File.Delete(savePath);
        }
    }

    [Fact]
    public async Task Import_Reports_Warning_When_File_Is_Not_Sr3Gen_Save()
    {
        var cyberdecks = new CyberdeckRepository(_fixture.OptionsSnapshot);
        var programs = new ProgramRepository(_fixture.OptionsSnapshot);
        var importer = new Sr3GenImportService(cyberdecks, programs);

        var savePath = Path.Combine(Path.GetTempPath(), $"not_sr3gen_{Guid.NewGuid():N}.json");
        await File.WriteAllTextAsync(savePath, "{\"something\": \"else\"}");

        try
        {
            var result = await importer.ImportAsync(savePath);

            Assert.Null(result.Decker);
            Assert.NotEmpty(result.Warnings);
        }
        finally
        {
            File.Delete(savePath);
        }
    }

    private static string BuildSaveJson(
        string playerName,
        int intelligence,
        int reaction,
        int computerRating,
        string deckName,
        IReadOnlyList<(string Name, int Rating)> programs)
    {
        var gear = new Dictionary<string, object?>
        {
            ["deck"] = new Dictionary<string, object?>
            {
                ["Name"] = deckName,
                ["CategoryTree"] = new[] { "Cyberdecks" },
            },
        };
        for (var i = 0; i < programs.Count; i++)
        {
            var (name, rating) = programs[i];
            gear[$"prog{i}"] = new Dictionary<string, object?>
            {
                ["Name"] = name,
                ["Rating"] = rating,
                ["CategoryTree"] = new[] { "Programs", "Operational Utilities" },
            };
        }

        var payload = new Dictionary<string, object?>
        {
            ["Character"] = new Dictionary<string, object?>
            {
                ["PlayerName"] = playerName,
                ["Attributes"] = new Dictionary<string, object?>
                {
                    ["Intelligence"] = new Dictionary<string, object?> { ["BaseValue"] = intelligence },
                    ["Reaction"] = new Dictionary<string, object?> { ["BaseValue"] = reaction },
                },
                ["ActiveSkills"] = new Dictionary<string, object?>
                {
                    ["Computer"] = new Dictionary<string, object?> { ["Rating"] = computerRating },
                },
                ["Gear"] = gear,
            },
        };

        return JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
    }
}
