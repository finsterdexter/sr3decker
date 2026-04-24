using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;

namespace SR3Decker.Simulation.Ic;

/// <summary>
/// Dispatches each active IC's turn to the behavior registered for its type.
/// Every <see cref="IcType"/> must have a matching behavior registered — startup throws otherwise.
/// </summary>
public sealed class IcRuntime
{
    private readonly Dictionary<IcType, IIcBehavior> _behaviors = new();

    public IcRuntime(IEnumerable<IIcBehavior> behaviors)
    {
        foreach (var behavior in behaviors)
        {
            foreach (var type in behavior.Handles)
            {
                _behaviors[type] = behavior;
            }
        }

        var missing = Enum.GetValues<IcType>()
            .Where(t => !_behaviors.ContainsKey(t))
            .ToList();
        if (missing.Count > 0)
        {
            throw new InvalidOperationException(
                "Missing IC behaviors for: " + string.Join(", ", missing));
        }
    }

    public IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session) =>
        _behaviors[ic.Definition.Type].ExecuteTurn(ic, session);
}
