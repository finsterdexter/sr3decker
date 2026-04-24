using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;

namespace SR3Decker.Simulation.Ic;

/// <summary>Strategy for one IC type's turn. One implementation per distinct IC behavior pattern.</summary>
public interface IIcBehavior
{
    IReadOnlyCollection<IcType> Handles { get; }
    IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session);
}
