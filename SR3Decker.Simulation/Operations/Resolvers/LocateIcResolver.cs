using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Locate IC (SR3 core p.216). Find an IC program active in the node.</summary>
public sealed class LocateIcResolver : OperationResolverBase
{
    public LocateIcResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.LocateIc;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded)
        {
            var revealed = 0;
            foreach (var ic in context.Session.ActiveIc.Where(ic => !ic.Crashed && !ic.IsVisibleToDecker))
            {
                ic.IsVisibleToDecker = true;
                revealed++;
            }
            if (revealed > 0)
            {
                result = result with
                {
                    Summary = $"{result.Summary} Revealed {revealed} hidden IC.",
                };
            }
        }
        return result;
    }
}
