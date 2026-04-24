using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Security;

namespace SR3Decker.Simulation.Hosts;

/// <summary>
/// Procedural host generator per SR3 core p.205.
/// Color determines security-rating band; subsystem ratings vary around the security rating.
/// </summary>
public static class HostGenerator
{
    /// <summary>Host archetypes that bias subsystem ratings toward a purpose.</summary>
    public enum Archetype
    {
        General,
        DataFortress,   // higher Files, lower Slave
        SecurityHub,    // higher Control, higher Access
        ResearchNode,   // higher Index, higher Files
        RetailNetwork,  // lower everything
        MilitaryNode,   // higher everything, deadlier sheaf
    }

    /// <summary>
    /// Generate a fresh host of the given color. Security rating is rolled within the
    /// canonical band for that color (Blue 1–3, Green 4–6, Orange 7–9, Red 10–12).
    /// Subsystem ratings are security rating ± small variance, with optional archetype bias.
    /// </summary>
    public static Host Generate(SystemColor color, IRandomProvider random, Archetype archetype = Archetype.General)
    {
        var (minRating, maxRating) = color switch
        {
            SystemColor.Blue => (1, 3),
            SystemColor.Green => (4, 6),
            SystemColor.Orange => (7, 9),
            SystemColor.Red => (10, 12),
            SystemColor.Black => (13, 15),
            SystemColor.Ultraviolet => (16, 20),
            _ => (4, 6),
        };

        var securityRating = random.Next(minRating, maxRating + 1);

        var subsystems = new[]
        {
            Subsystem.Access,
            Subsystem.Control,
            Subsystem.Index,
            Subsystem.Files,
            Subsystem.Slave,
        };

        var ratings = subsystems.Select(s => RollSubsystemRating(securityRating, s, archetype, random)).ToArray();

        var host = new Host
        {
            Id = random.Next(1000, int.MaxValue),
            Name = GenerateName(color, archetype, random),
            Color = color,
            SecurityRating = securityRating,
            Subsystems = new[]
            {
                new SubsystemRating(Subsystem.Access, color, ratings[0]),
                new SubsystemRating(Subsystem.Control, color, ratings[1]),
                new SubsystemRating(Subsystem.Index, color, ratings[2]),
                new SubsystemRating(Subsystem.Files, color, ratings[3]),
                new SubsystemRating(Subsystem.Slave, color, ratings[4]),
            },
            Description = GenerateDescription(color, securityRating, archetype),
        };

        // Generate the sheaf procedurally per SR3 p.210.
        var sheaf = SecuritySheafGenerator.Generate(host, random);
        host = host with { Sheaf = sheaf };

        return host;
    }

    private static int RollSubsystemRating(int securityRating, Subsystem subsystem, Archetype archetype, IRandomProvider random)
    {
        // Base variance: security rating ± (1d3 - 2) → -1, 0, or +1.
        var variance = random.Next(1, 4) - 2;
        var rating = securityRating + variance;

        // Archetype bias: ±1 or ±2 to specific subsystems.
        rating += archetype switch
        {
            Archetype.DataFortress => subsystem switch
            {
                Subsystem.Files => +2,
                Subsystem.Slave => -1,
                _ => 0,
            },
            Archetype.SecurityHub => subsystem switch
            {
                Subsystem.Control => +2,
                Subsystem.Access => +1,
                Subsystem.Files => -1,
                _ => 0,
            },
            Archetype.ResearchNode => subsystem switch
            {
                Subsystem.Index => +2,
                Subsystem.Files => +1,
                Subsystem.Control => -1,
                _ => 0,
            },
            Archetype.RetailNetwork => subsystem switch
            {
                Subsystem.Access => -1,
                Subsystem.Slave => -1,
                Subsystem.Control => -1,
                _ => 0,
            },
            Archetype.MilitaryNode => subsystem switch
            {
                Subsystem.Control => +2,
                Subsystem.Access => +1,
                Subsystem.Index => +1,
                _ => 0,
            },
            _ => 0,
        };

        return Math.Max(1, rating);
    }

    private static string GenerateName(SystemColor color, Archetype archetype, IRandomProvider random)
    {
        var prefix = archetype switch
        {
            Archetype.DataFortress => "Data Fortress",
            Archetype.SecurityHub => "Security Hub",
            Archetype.ResearchNode => "Research Node",
            Archetype.RetailNetwork => "Retail Net",
            Archetype.MilitaryNode => "Military Grid",
            _ => "Host",
        };

        var suffix = color switch
        {
            SystemColor.Blue => random.Next(1, 4) switch { 1 => "Alpha", 2 => "Public", _ => "Open" },
            SystemColor.Green => random.Next(1, 4) switch { 1 => "Corp", 2 => "Office", _ => "LAN" },
            SystemColor.Orange => random.Next(1, 4) switch { 1 => "Restricted", 2 => "Secure", _ => "R&D" },
            SystemColor.Red => random.Next(1, 4) switch { 1 => "Black", 2 => "War", _ => "Ops" },
            _ => "Node",
        };

        return $"{prefix} {suffix}";
    }

    private static string GenerateDescription(SystemColor color, int securityRating, Archetype archetype)
    {
        var archetypeDesc = archetype switch
        {
            Archetype.DataFortress => "Heavy file encryption and data warehousing.",
            Archetype.SecurityHub => "Tight access control and administrative lockdown.",
            Archetype.ResearchNode => "High-index search and experimental data storage.",
            Archetype.RetailNetwork => "Lightweight POS and inventory management.",
            Archetype.MilitaryNode => "Lethal counter-intrusion protocols active.",
            _ => "General-purpose corporate host.",
        };

        return $"{color}-{securityRating}. {archetypeDesc}";
    }
}
