using SR3Decker.Data.Ic;
using SR3Decker.Data.Operations;
using SR3Decker.Database.Connection;
using SR3Decker.Database.Decks;
using SR3Decker.Database.Ic;
using SR3Decker.Database.Operations;

namespace SR3Decker.Database.Test;

/// <summary>
/// Comprehensive coverage sweeps the plan's Phase 2 verification calls for:
/// every SystemOperationKind has a seeded row, every IcType maps to a real gear row,
/// every cyberdeck loads with a non-zero MPCP.
/// </summary>
public sealed class Phase2CoverageTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public Phase2CoverageTests(DatabaseFixture fixture) => _fixture = fixture;

    public static IEnumerable<object[]> AllOperationKinds() =>
        Enum.GetValues<SystemOperationKind>().Select(k => new object[] { k });

    [Theory]
    [MemberData(nameof(AllOperationKinds))]
    public void Every_SystemOperationKind_Has_A_Seeded_Row(SystemOperationKind kind)
    {
        var initializer = new SidecarDatabaseInitializer(_fixture.OptionsSnapshot);
        var repo = new SystemOperationRepository(_fixture.OptionsSnapshot, initializer);

        var spec = repo.GetByKind(kind);
        Assert.NotNull(spec);
        Assert.Equal(kind, spec!.Kind);
        Assert.False(string.IsNullOrWhiteSpace(spec.DisplayName));
    }

    public static IEnumerable<object[]> AllIcTypes() =>
        Enum.GetValues<IcType>().Select(t => new object[] { t });

    [Theory]
    [MemberData(nameof(AllIcTypes))]
    public void Every_IcType_Has_A_Matching_Catalog_Entry(IcType type)
    {
        var repo = new IcRepository(_fixture.OptionsSnapshot);

        // Every IcType must have at least one IcDefinition in the catalog.
        var match = repo.All.FirstOrDefault(ic => ic.Type == type);
        Assert.True(match is not null,
            $"No IC catalog entry found for {type} — sr3gen DB schema may have drifted.");
    }

    [Fact]
    public void Every_Cyberdeck_Has_A_Positive_Mpcp_Rating()
    {
        var repo = new CyberdeckRepository(_fixture.OptionsSnapshot);

        Assert.NotEmpty(repo.All);
        Assert.All(repo.All, deck =>
        {
            Assert.False(string.IsNullOrWhiteSpace(deck.Name));
            Assert.True(deck.Mpcp > 0,
                $"Cyberdeck '{deck.Name}' loaded with non-positive MPCP ({deck.Mpcp}).");
        });
    }

    [Fact]
    public void Cyberdeck_Persona_Ratings_Default_To_Mpcp()
    {
        var repo = new CyberdeckRepository(_fixture.OptionsSnapshot);

        // Default loader assigns every persona rating to MPCP so the player can only dial down.
        Assert.All(repo.All, deck =>
        {
            Assert.Equal(deck.Mpcp, deck.PersonaBod);
            Assert.Equal(deck.Mpcp, deck.PersonaEvasion);
            Assert.Equal(deck.Mpcp, deck.PersonaMasking);
            Assert.Equal(deck.Mpcp, deck.PersonaSensor);
        });
    }
}
