namespace SR3Decker.Data.Programs;

/// <summary>
/// Program (utility) categories from SR3 core p.220 and Matrix supp. "Utilities" chapter.
/// Persona programs (Bod/Evasion/Masking/Sensor) are not listed here — they live on the Cyberdeck.
/// </summary>
public enum ProgramType
{
    Operational,
    Special,
    Offensive,
    Defensive,
    Frame,
    Agent,
    Ic,
    Worm,
    OtakuComplexForm,
}
