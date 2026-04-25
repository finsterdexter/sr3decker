using SR3Decker.Data.Session;

namespace SR3Decker.Simulation.Security;

/// <summary>
/// Mutates a <see cref="MatrixSession"/>'s per-host or per-grid tally. Centralised so all
/// tally changes flow through one spot — easier to log and test.
/// </summary>
public static class SecurityTally
{
    // --- Host tally ---
    public static int Increase(MatrixSession session, int hostId, int delta)
    {
        if (delta <= 0) return session.HostTallies.GetValueOrDefault(hostId);

        var current = session.HostTallies.GetValueOrDefault(hostId);
        var next = current + delta;
        session.HostTallies[hostId] = next;
        return next;
    }

    public static int Decrease(MatrixSession session, int hostId, int delta)
    {
        if (delta <= 0) return session.HostTallies.GetValueOrDefault(hostId);

        var current = session.HostTallies.GetValueOrDefault(hostId);
        var next = Math.Max(0, current - delta);
        session.HostTallies[hostId] = next;
        return next;
    }

    public static void Reset(MatrixSession session, int hostId) =>
        session.HostTallies[hostId] = 0;

    // --- Grid tally ---
    public static int IncreaseGrid(MatrixSession session, int gridId, int delta)
    {
        if (delta <= 0) return session.GridTallies.GetValueOrDefault(gridId);

        var current = session.GridTallies.GetValueOrDefault(gridId);
        var next = current + delta;
        session.GridTallies[gridId] = next;
        return next;
    }

    public static int DecreaseGrid(MatrixSession session, int gridId, int delta)
    {
        if (delta <= 0) return session.GridTallies.GetValueOrDefault(gridId);

        var current = session.GridTallies.GetValueOrDefault(gridId);
        var next = Math.Max(0, current - delta);
        session.GridTallies[gridId] = next;
        return next;
    }

    public static void ResetGrid(MatrixSession session, int gridId) =>
        session.GridTallies[gridId] = 0;
}
