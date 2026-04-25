using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SR3Decker.Avalonia.Services.Sr3GenImport;
using SR3Decker.Data.Deck;
using SR3Decker.Data.Decker;
using SR3Decker.Database.Decks;
using SR3Decker.Database.Programs;
using Program = SR3Decker.Data.Programs.Program;

namespace SR3Decker.Avalonia.ViewModels.Tabs;

/// <summary>
/// Decker tab: compact layout. Pick a deck, set persona programs with NumericUpDown,
/// load utilities. Persona total is capped at MPCP × 3 (SR3 core p.206).
/// </summary>
public partial class DeckerTabViewModel : ViewModelBase
{
    private readonly CyberdeckRepository _cyberdecks;
    private readonly ProgramRepository _programs;
    private readonly ISr3GenImportService _importer;

    public DeckerTabViewModel(
        CyberdeckRepository cyberdecks,
        ProgramRepository programs,
        ISr3GenImportService importer)
    {
        _cyberdecks = cyberdecks;
        _programs = programs;
        _importer = importer;

        Cyberdecks = new ObservableCollection<Cyberdeck>(_cyberdecks.All);
        ProgramNames = new ObservableCollection<string>(_programs.DistinctProgramNames());
        LoadedPrograms = new ObservableCollection<Program>();

        Name = "Jane Decker";
        ComputerSkill = 6;
        Intelligence = 6;
        Reaction = 4;
        Willpower = 6;

        SelectedCyberdeck = Cyberdecks.FirstOrDefault(d => d.Name.Contains("Novatech"));
    }

    public ObservableCollection<Cyberdeck> Cyberdecks { get; }
    public ObservableCollection<string> ProgramNames { get; }
    public ObservableCollection<Program> LoadedPrograms { get; }

    [ObservableProperty] private Cyberdeck? _selectedCyberdeck;
    [ObservableProperty] private string _name = "";
    [ObservableProperty] private int _computerSkill;
    [ObservableProperty] private int _intelligence;
    [ObservableProperty] private int _reaction;
    [ObservableProperty] private int _willpower;

    [ObservableProperty] private int _personaBod;
    [ObservableProperty] private int _personaEvasion;
    [ObservableProperty] private int _personaMasking;
    [ObservableProperty] private int _personaSensor;

    [ObservableProperty] private string? _selectedProgramName;
    [ObservableProperty] private int _selectedProgramRating = 5;
    [ObservableProperty] private string? _importStatus;

    public int HackingPool => ComputerSkill + Intelligence;
    public int CombatPool => (ComputerSkill + Reaction) / 2;
    public int PersonaMaxRating => SelectedCyberdeck?.Mpcp ?? 12;
    public int PersonaMaxTotal => (SelectedCyberdeck?.Mpcp ?? 12) * 3;
    public int PersonaTotal => PersonaBod + PersonaEvasion + PersonaMasking + PersonaSensor;
    public bool PersonaOverBudget => PersonaTotal > PersonaMaxTotal;

    public string PersonaHint => $"Total {PersonaTotal} / {PersonaMaxTotal}  (each ≤ {PersonaMaxRating})";
    public string DeckStats => SelectedCyberdeck is null
        ? "No deck selected."
        : $"MPCP {SelectedCyberdeck.Mpcp}  •  Hardening {SelectedCyberdeck.Hardening}  •  Active {SelectedCyberdeck.ActiveMemory} Mp  •  Storage {SelectedCyberdeck.StorageMemory} Mp  •  I/O {SelectedCyberdeck.IoSpeed}  •  RI {SelectedCyberdeck.ResponseIncrease}";

    public string MemorySummary => SelectedCyberdeck is null
        ? "—"
        : $"{LoadedPrograms.Sum(p => p.SizeMp)} / {SelectedCyberdeck.ActiveMemory} Mp";

    partial void OnComputerSkillChanged(int value)
    {
        OnPropertyChanged(nameof(HackingPool));
        OnPropertyChanged(nameof(CombatPool));
    }

    partial void OnIntelligenceChanged(int value) => OnPropertyChanged(nameof(HackingPool));
    partial void OnReactionChanged(int value) => OnPropertyChanged(nameof(CombatPool));

    partial void OnSelectedCyberdeckChanged(Cyberdeck? value)
    {
        OnPropertyChanged(nameof(PersonaMaxRating));
        OnPropertyChanged(nameof(PersonaMaxTotal));
        OnPropertyChanged(nameof(PersonaHint));
        OnPropertyChanged(nameof(DeckStats));
        OnPropertyChanged(nameof(MemorySummary));

        if (value is not null)
        {
            ResetPersonaToDefault(value);
        }
    }

    partial void OnPersonaBodChanged(int value) => RefreshPersonaState();
    partial void OnPersonaEvasionChanged(int value) => RefreshPersonaState();
    partial void OnPersonaMaskingChanged(int value) => RefreshPersonaState();
    partial void OnPersonaSensorChanged(int value) => RefreshPersonaState();

    private void RefreshPersonaState()
    {
        OnPropertyChanged(nameof(PersonaTotal));
        OnPropertyChanged(nameof(PersonaOverBudget));
        OnPropertyChanged(nameof(PersonaHint));
    }

    private void ResetPersonaToDefault(Cyberdeck deck)
    {
        // Default: distribute MPCP × 3 evenly across four persona programs.
        var perProgram = Math.Max(1, deck.Mpcp * 3 / 4);
        PersonaBod = perProgram;
        PersonaEvasion = perProgram;
        PersonaMasking = perProgram;
        PersonaSensor = perProgram;
    }

    public void AddProgram()
    {
        if (string.IsNullOrWhiteSpace(SelectedProgramName)) return;
        if (SelectedCyberdeck is null)
        {
            ImportStatus = "Pick a cyberdeck first.";
            return;
        }

        var program = _programs.GetByNameAndRating(SelectedProgramName, SelectedProgramRating);
        if (program is null)
        {
            ImportStatus = $"'{SelectedProgramName}' r{SelectedProgramRating} not found.";
            return;
        }
        if (LoadedPrograms.Any(p => p.Name == program.Name && p.Rating == program.Rating))
        {
            ImportStatus = $"{program.Name} r{program.Rating} already loaded.";
            return;
        }

        var used = LoadedPrograms.Sum(p => p.SizeMp);
        if (used + program.SizeMp > SelectedCyberdeck.ActiveMemory)
        {
            ImportStatus = $"Not enough memory — need {program.SizeMp} Mp, have {SelectedCyberdeck.ActiveMemory - used} Mp free.";
            return;
        }

        LoadedPrograms.Add(program);
        OnPropertyChanged(nameof(MemorySummary));
        ImportStatus = $"Loaded {program.Name} r{program.Rating}. Memory: {MemorySummary}.";
    }

    public void RemoveProgram(Program program)
    {
        LoadedPrograms.Remove(program);
        OnPropertyChanged(nameof(MemorySummary));
        ImportStatus = $"Unloaded {program.Name} r{program.Rating}. Memory: {MemorySummary}.";
    }

    [RelayCommand]
    public async Task ImportFromSr3GenAsync(string? filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            ImportStatus = "Pick a valid sr3gen save file first.";
            return;
        }

        var result = await _importer.ImportAsync(filePath);
        if (!result.Succeeded || result.Decker is null)
        {
            ImportStatus = "Import failed: " + string.Join(" • ", result.Warnings);
            return;
        }

        Name = result.Decker.Name;
        ComputerSkill = result.Decker.ComputerSkill;
        Intelligence = result.Decker.Intelligence;
        Reaction = result.Decker.Reaction;
        Willpower = result.Decker.Willpower;
        SelectedCyberdeck = result.Decker.Cyberdeck;
        PersonaBod = result.Decker.Cyberdeck.PersonaBod;
        PersonaEvasion = result.Decker.Cyberdeck.PersonaEvasion;
        PersonaMasking = result.Decker.Cyberdeck.PersonaMasking;
        PersonaSensor = result.Decker.Cyberdeck.PersonaSensor;
        LoadedPrograms.Clear();
        foreach (var program in result.Decker.LoadedPrograms)
        {
            LoadedPrograms.Add(program);
        }

        ImportStatus = result.Warnings.Count == 0
            ? $"Imported {result.Decker.Name}."
            : $"Imported with warnings: {string.Join(" • ", result.Warnings)}";
    }

    public void LoadFromDecker(Decker decker)
    {
        Name = decker.Name;
        ComputerSkill = decker.ComputerSkill;
        Intelligence = decker.Intelligence;
        Reaction = decker.Reaction;
        Willpower = decker.Willpower;

        SelectedCyberdeck = Cyberdecks.FirstOrDefault(d =>
            d.Name == decker.Cyberdeck.Name && d.Mpcp == decker.Cyberdeck.Mpcp)
            ?? Cyberdecks.FirstOrDefault(d => d.Mpcp == decker.Cyberdeck.Mpcp)
            ?? SelectedCyberdeck;

        if (SelectedCyberdeck is not null)
        {
            PersonaBod = Math.Clamp(decker.Cyberdeck.PersonaBod, 1, SelectedCyberdeck.Mpcp);
            PersonaEvasion = Math.Clamp(decker.Cyberdeck.PersonaEvasion, 1, SelectedCyberdeck.Mpcp);
            PersonaMasking = Math.Clamp(decker.Cyberdeck.PersonaMasking, 1, SelectedCyberdeck.Mpcp);
            PersonaSensor = Math.Clamp(decker.Cyberdeck.PersonaSensor, 1, SelectedCyberdeck.Mpcp);
        }

        LoadedPrograms.Clear();
        foreach (var program in decker.LoadedPrograms)
        {
            LoadedPrograms.Add(program);
        }

        ImportStatus = $"Restored {decker.Name} ({decker.LoadedPrograms.Count} programs).";
    }

    public Decker? BuildDecker()
    {
        if (SelectedCyberdeck is null) return null;
        if (PersonaOverBudget)
        {
            ImportStatus = $"Persona programs exceed budget ({PersonaTotal} / {PersonaMaxTotal}). Reduce ratings.";
            return null;
        }

        var deck = SelectedCyberdeck with
        {
            PersonaBod = PersonaBod,
            PersonaEvasion = PersonaEvasion,
            PersonaMasking = PersonaMasking,
            PersonaSensor = PersonaSensor,
        };
        return new Decker
        {
            Name = Name,
            ComputerSkill = ComputerSkill,
            Intelligence = Intelligence,
            Reaction = Reaction,
            Willpower = Willpower,
            KarmaPoolMax = 1,
            CombatPoolMax = CombatPool,
            Cyberdeck = deck,
            LoadedPrograms = LoadedPrograms.ToList(),
        };
    }
}
