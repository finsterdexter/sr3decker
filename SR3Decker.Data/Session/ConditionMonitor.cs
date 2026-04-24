namespace SR3Decker.Data.Session;

/// <summary>
/// Simple condition monitor for the decker's persona (stun) or cyberdeck (physical).
/// Boxes filled accumulate; wound modifiers derive from the boxes filled vs the track size.
/// </summary>
public sealed class ConditionMonitor
{
    public int BoxesFilled { get; set; }
    public int TrackSize { get; init; } = 10;

    public bool IsIncapacitated => BoxesFilled >= TrackSize;
    public bool IsOverflowed => BoxesFilled > TrackSize;
}
