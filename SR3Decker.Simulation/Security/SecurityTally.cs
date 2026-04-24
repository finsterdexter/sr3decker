using SR3Decker.Data.Session;

namespace SR3Decker.Simulation.Security;

/// <summary>
/// Mutates a <see cref="MatrixSession"/>'s per-host tally. Centralised so all
/// tally changes flow through one spot — easier to log and test.
/// </summary>
public static class SecurityTally
{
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
}
