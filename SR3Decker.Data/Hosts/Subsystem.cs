namespace SR3Decker.Data.Hosts;

/// <summary>Host subsystems (SR3 core p.205–206).</summary>
public enum Subsystem
{
    Access,
    Control,
    Index,
    Files,
    Slave,
}

/// <summary>A host's rating for a single subsystem — colour + numeric value.</summary>
public sealed record SubsystemRating(Subsystem Subsystem, SystemColor Color, int Rating);
