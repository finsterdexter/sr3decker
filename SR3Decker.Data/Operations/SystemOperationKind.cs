namespace SR3Decker.Data.Operations;

/// <summary>
/// Every Matrix System Operation — SR3 core p.214–219 + Matrix supp. p.95–102.
/// Each enum value maps 1:1 with a row in the sidecar <c>system_operations</c> table
/// and with an operation resolver class in SR3Decker.Simulation.
/// </summary>
public enum SystemOperationKind
{
    // Core rulebook (p.214–219)
    AnalyzeHost,
    AnalyzeIcon,
    AnalyzeSubsystem,
    AnalyzeSecurity,
    DownloadFile,
    EditFile,
    GracefulLogoff,
    JackOut,
    LocateFile,
    LocateDecker,
    LocateFrame,
    LocateHost,
    LogonToHost,
    LogonToLtg,
    LogonToRtg,
    LogonToPltg,
    MonitorSlave,
    NullOperation,
    ReadFile,
    SwapMemory,
    UploadFile,
    ValidateAccount,
    TransferData,

    // Matrix supplement (p.95–102)
    AbortHostShutdown,
    AlterIcon,
    AnalyzeOperation,
    BlockSystemOperation,
    CrashApplication,
    CrashHost,
    Decoy,
    DisarmDataBomb,
    Disinfect,
    DumpLog,
    EncryptAccess,
    EncryptFile,
    EncryptSlave,
    FreezeVanishingSan,
    Infect,
    InterceptData,
    InvalidateAccount,
    LocatePaydata,
    LocateTortoiseUsers,
    RedirectDatatrail,
    RelocateTrace,
    RestrictIcon,
    ScanIcon,
    SendData,
    TraceMxpAddress,
    Triangulate,
    SpoofJackpoint,
}
