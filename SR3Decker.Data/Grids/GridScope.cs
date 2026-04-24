namespace SR3Decker.Data.Grids;

/// <summary>Matrix grid hierarchy (SR3 core p.202–203, Matrix supp. p.46–48).</summary>
public enum GridScope
{
    /// <summary>Private Local Telecommunications Grid — a private network (supp. p.48).</summary>
    Pltg,
    /// <summary>Local Telecommunications Grid — citywide public grid.</summary>
    Ltg,
    /// <summary>Regional Telecommunications Grid — connects LTGs across a region/country.</summary>
    Rtg,
}
