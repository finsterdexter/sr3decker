using System.Text.Json.Serialization;
using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Paydata;
using SR3Decker.Data.Programs;
using SR3Decker.Data.Session;

namespace SR3Decker.Simulation.Session;

/// <summary>
/// Source-generated JSON metadata for <see cref="MatrixSession"/> and its graph.
/// Using source generators (per plan) avoids reflection-based trimming surprises.
/// Every serializable type in the graph is explicitly registered so the generator emits
/// complete metadata — including the polymorphic <see cref="PathSegment"/> derivatives.
/// </summary>
[JsonSourceGenerationOptions(
    WriteIndented = true,
    UseStringEnumConverter = true,
    GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(MatrixSession))]
[JsonSerializable(typeof(Data.Decker.Decker))]
[JsonSerializable(typeof(Data.Deck.Cyberdeck))]
[JsonSerializable(typeof(Program))]
[JsonSerializable(typeof(Data.Icons.Icon))]
[JsonSerializable(typeof(PathSegment))]
[JsonSerializable(typeof(JackpointSegment))]
[JsonSerializable(typeof(GridSegment))]
[JsonSerializable(typeof(HostSegment))]
[JsonSerializable(typeof(Jackpoint))]
[JsonSerializable(typeof(Grid))]
[JsonSerializable(typeof(Host))]
[JsonSerializable(typeof(SecuritySheaf))]
[JsonSerializable(typeof(SheafStep))]
[JsonSerializable(typeof(SubsystemRating))]
[JsonSerializable(typeof(IcInstance))]
[JsonSerializable(typeof(IcDefinition))]
[JsonSerializable(typeof(PaydataFile))]
[JsonSerializable(typeof(LogEntry))]
[JsonSerializable(typeof(RollSnapshot))]
[JsonSerializable(typeof(ConditionMonitor))]
[JsonSerializable(typeof(HostKnowledge))]
[JsonSerializable(typeof(Dictionary<int, int>))]
public sealed partial class MatrixSessionJsonContext : JsonSerializerContext
{
}
