using System.Collections.ObjectModel;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Session;

namespace SR3Decker.Avalonia.ViewModels.Tabs;

/// <summary>Live tail of the session log — every entry appended by the session service shows up here.</summary>
public sealed partial class LogTabViewModel : ViewModelBase
{
    private readonly IMatrixSessionService _session;
    private int _lastEntryCount;

    public LogTabViewModel(IMatrixSessionService session)
    {
        _session = session;
        Entries = new ObservableCollection<LogEntry>();
        _session.SessionChanged += (_, _) => RefreshFromSession();
    }

    public ObservableCollection<LogEntry> Entries { get; }

    private void RefreshFromSession()
    {
        try
        {
            var log = _session.Session.Log;
            for (var i = _lastEntryCount; i < log.Count; i++)
            {
                Entries.Add(log[i]);
            }
            _lastEntryCount = log.Count;
        }
        catch (InvalidOperationException)
        {
            // No active session yet — fine.
        }
    }
}
