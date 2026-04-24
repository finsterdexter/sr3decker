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
/// Decker tab: pick a prebuilt cyberdeck from the catalog, adjust the four persona program
/// ratings (Bod / Evasion / Masking / Sensor, each bounded by MPCP), assemble a utility
/// loadout by name + rating, and build a <see cref="Decker"/> for the Connect tab.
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

        SelectedCyberdeck = Cyberdecks.FirstOrDefault(d => d.Name.Contains("Novatech"));
        LoadedPrograms = new ObservableCollection<Program>();

        Name = "Jane Decker";
        ComputerSkill = 6;
        Intelligence = 6;
        Reaction = 4;

        // Persona defaults — OnSelectedCyberdeckChanged will re-sync after the initial ctor assignment.
        if (SelectedCyberdeck is not null) ResetPersonaToMpcp(SelectedCyberdeck);
    }

    public ObservableCollection<Cyberdeck> Cyberdecks { get; }
    public ObservableCollection<string> ProgramNames { get; }
    public ObservableCollection<Program> LoadedPrograms { get; }

    [ObservableProperty] private Cyberdeck? _selectedCyberdeck;
    [ObservableProperty] private string _name = "";
    [ObservableProperty] private int _computerSkill;
    [ObservableProperty] private int _intelligence;
    [ObservableProperty] private int _reaction;

    [ObservableProperty] private int _personaBod;
    [ObservableProperty] private int _personaEvasion;
    [ObservableProperty] private int _personaMasking;
    [ObservableProperty] private int _personaSensor;

    [ObservableProperty] private string? _selectedProgramName;
    [ObservableProperty] private int _selectedProgramRating = 5;
    [ObservableProperty] private string? _importStatus;

    public string MemorySummary => SelectedCyberdeck is null
        ? "Pick a cyberdeck to see memory usage."
        : $"Active Memory: {LoadedPrograms.Sum(p => p.SizeMp)} / {SelectedCyberdeck.ActiveMemory} Mp";

    public int HackingPool => ComputerSkill + Intelligence;
    public int PersonaMaxRating => SelectedCyberdeck?.Mpcp ?? 12;

    partial void OnComputerSkillChanged(int value) => OnPropertyChanged(nameof(HackingPool));
    partial void OnIntelligenceChanged(int value) => OnPropertyChanged(nameof(HackingPool));

    partial void OnSelectedCyberdeckChanged(Cyberdeck? value)
    {
        OnPropertyChanged(nameof(PersonaMaxRating));
        if (value is not null)
        {
            ResetPersonaToMpcp(value);
        }
    }

    // Clamp persona ratings to [1, MPCP] if the deck changes to one with a lower cap.
    partial void OnPersonaBodChanged(int value) => _personaBod = Clamp(value);
    partial void OnPersonaEvasionChanged(int value) => _personaEvasion = Clamp(value);
    partial void OnPersonaMaskingChanged(int value) => _personaMasking = Clamp(value);
    partial void OnPersonaSensorChanged(int value) => _personaSensor = Clamp(value);

    private int Clamp(int value) => Math.Clamp(value, 1, PersonaMaxRating);

    private void ResetPersonaToMpcp(Cyberdeck deck)
    {
        PersonaBod = deck.Mpcp;
        PersonaEvasion = deck.Mpcp;
        PersonaMasking = deck.Mpcp;
        PersonaSensor = deck.Mpcp;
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
            ImportStatus = $"Program '{SelectedProgramName}' rating {SelectedProgramRating} not found.";
            return;
        }
        if (LoadedPrograms.Any(p => p.Name == program.Name && p.Rating == program.Rating))
        {
            ImportStatus = $"{program.Name} r{program.Rating} is already loaded.";
            return;
        }

        var used = LoadedPrograms.Sum(p => p.SizeMp);
        if (used + program.SizeMp > SelectedCyberdeck.ActiveMemory)
        {
            ImportStatus = $"Not enough Active Memory — {program.SizeMp} Mp needed, {SelectedCyberdeck.ActiveMemory - used} Mp free.";
            return;
        }

        LoadedPrograms.Add(program);
        ImportStatus = $"Loaded {program.Name} r{program.Rating} ({program.SizeMp} Mp). Active: {used + program.SizeMp}/{SelectedCyberdeck.ActiveMemory} Mp.";
    }

    public void RemoveProgram(Program program)
    {
        LoadedPrograms.Remove(program);
        if (SelectedCyberdeck is not null)
        {
            var used = LoadedPrograms.Sum(p => p.SizeMp);
            ImportStatus = $"Unloaded {program.Name} r{program.Rating}. Active: {used}/{SelectedCyberdeck.ActiveMemory} Mp.";
        }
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

        // Match the saved cyberdeck to a catalog entry by name + MPCP.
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
        // Project the VM's chosen persona ratings onto the picked cyberdeck record so the session
        // uses the player's assignment rather than the catalog defaults.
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
            KarmaPoolMax = 1,
            CombatPoolMax = (ComputerSkill + Reaction) / 2,
            Cyberdeck = deck,
            LoadedPrograms = LoadedPrograms.ToList(),
        };
    }
}
