using SR3Decker.Data.Deck;

namespace SR3Decker.Simulation.Construction;

/// <summary>Extensions that convert a validated blueprint into a runnable <see cref="Cyberdeck"/>.</summary>
public static class CyberterminalAssembly
{
    public static Cyberdeck AsCyberdeck(this CyberterminalEstimate estimate)
    {
        if (!estimate.Validation.IsLegal)
            throw new InvalidOperationException(
                "Blueprint failed validation: " + string.Join("; ", estimate.Validation.Errors));

        var bp = estimate.Blueprint;
        return new Cyberdeck
        {
            Name = bp.Name,
            Mpcp = bp.Mpcp,
            Hardening = bp.Hardening,
            ActiveMemory = bp.ActiveMemory,
            StorageMemory = bp.StorageMemory,
            IoSpeed = bp.IoSpeed,
            ResponseIncrease = bp.ResponseIncrease,
            IccmBiofeedbackFilter = bp.IccmBiofeedbackFilter,
            RealityFilter = bp.RealityFilter,
            PersonaBod = bp.PersonaBod,
            PersonaEvasion = bp.PersonaEvasion,
            PersonaMasking = bp.PersonaMasking,
            PersonaSensor = bp.PersonaSensor,
        };
    }
}

/// <summary>
/// Matrix supp. p.52–67 — computes total nuyen cost, Availability, and legal TN for a
/// <see cref="CyberterminalBlueprint"/> and validates that persona ratings are within the
/// MPCP-dictated envelope (supp. p.54: sum of four persona ratings ≤ MPCP × 3).
/// </summary>
public static class CyberterminalBuilder
{
    private const int MpcpBaseCost = 20_000;
    private const int ActiveMemoryMpCost = 100;
    private const int StorageMemoryMpCost = 25;

    public static CyberterminalEstimate Estimate(CyberterminalBlueprint bp)
    {
        var validation = Validate(bp);

        var mpcpCost = MpcpBaseCost * bp.Mpcp * bp.Mpcp;
        var hardeningCost = bp.Hardening * 10_000 * bp.Mpcp;
        var memoryCost = bp.ActiveMemory * ActiveMemoryMpCost + bp.StorageMemory * StorageMemoryMpCost;
        var ioCost = bp.IoSpeed * 50;
        var personaCost = (bp.PersonaBod + bp.PersonaEvasion + bp.PersonaMasking + bp.PersonaSensor) * 5_000;
        var responseCost = bp.ResponseIncrease * 50_000;
        var moduleCost = bp.Modules.Sum(m => m.CostNuyen);
        var filterCost = (bp.IccmBiofeedbackFilter ? 25_000 : 0)
                        + (bp.RealityFilter ? 50_000 : 0);

        var total = mpcpCost + hardeningCost + memoryCost + ioCost
                  + personaCost + responseCost + moduleCost + filterCost;

        var availability = Math.Max(4, bp.Mpcp * 2 + bp.Hardening);
        var constructionTn = Math.Max(4, bp.Mpcp - 2);

        return new CyberterminalEstimate
        {
            Blueprint = bp,
            NuyenCost = total,
            Availability = availability,
            ConstructionTn = constructionTn,
            Validation = validation,
        };
    }

    private static BlueprintValidation Validate(CyberterminalBlueprint bp)
    {
        var errors = new List<string>();

        var personaSum = bp.PersonaBod + bp.PersonaEvasion + bp.PersonaMasking + bp.PersonaSensor;
        var personaCap = bp.Mpcp * 3;
        if (personaSum > personaCap)
        {
            errors.Add($"Persona sum {personaSum} exceeds MPCP ({bp.Mpcp}) × 3 = {personaCap}.");
        }

        if (bp.Hardening > bp.Mpcp)
        {
            errors.Add($"Hardening {bp.Hardening} exceeds MPCP rating {bp.Mpcp}.");
        }

        if (bp.ActiveMemory < bp.Mpcp * 50)
        {
            errors.Add($"Active Memory {bp.ActiveMemory} Mp too low for MPCP {bp.Mpcp} (min {bp.Mpcp * 50} Mp).");
        }

        if (bp.IoSpeed <= 0) errors.Add("I/O Speed must be > 0.");

        return new BlueprintValidation
        {
            IsLegal = errors.Count == 0,
            Errors = errors,
        };
    }
}

public sealed record CyberterminalEstimate
{
    public required CyberterminalBlueprint Blueprint { get; init; }
    public required int NuyenCost { get; init; }
    public required int Availability { get; init; }
    public required int ConstructionTn { get; init; }
    public required BlueprintValidation Validation { get; init; }
}

public sealed record BlueprintValidation
{
    public required bool IsLegal { get; init; }
    public required IReadOnlyList<string> Errors { get; init; }
}
