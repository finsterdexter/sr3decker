using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Avalonia.ViewModels.Dialogs;

/// <summary>
/// Pre-roll dialog: shows base dice / TN / pool; Roll resolves the full exchange in-place —
/// decker's Matrix Test, host's opposed System Test, success count, pass/fail, and the
/// resulting tally delta. Caller reuses the returned rolls so operations don't re-roll.
/// </summary>
public partial class DiceRollDialogViewModel : ViewModelBase
{
    private readonly DiceRoller _dice;

    public DiceRollDialogViewModel(DiceRollRequest request, DiceRoller dice)
    {
        _dice = dice;
        Request = request;
        OperationLabel = request.OperationLabel;
        BaseDice = request.BaseDice;
        TargetNumber = request.TargetNumber;
        MaxPoolSpend = request.MaxPoolSpend;
        PoolSpend = Math.Min(request.DefaultPoolSpend, request.MaxPoolSpend);
        Description = request.Description;
        HostDice = Math.Max(0, request.HostSecurityRating);
        HostTargetNumber = Math.Max(2, request.DetectionFactor);
        RolledDice = new ObservableCollection<RolledDieViewModel>();
        HostRolledDice = new ObservableCollection<RolledDieViewModel>();
    }

    public DiceRollRequest Request { get; }
    public DiceRollOutcome? Outcome { get; private set; }

    [ObservableProperty] private string _operationLabel = "";
    [ObservableProperty] private int _baseDice;
    [ObservableProperty] private int _targetNumber;
    [ObservableProperty] private int _maxPoolSpend;
    [ObservableProperty] private int _poolSpend;
    [ObservableProperty] private bool _rerollOnes;
    [ObservableProperty] private string? _description;
    [ObservableProperty] private bool _hasRolled;
    [ObservableProperty] private int _successCount;
    [ObservableProperty] private int _hostSuccessCount;
    [ObservableProperty] private int _hostDice;
    [ObservableProperty] private int _hostTargetNumber;
    [ObservableProperty] private int _tallyDelta;
    [ObservableProperty] private bool _succeeded;
    [ObservableProperty] private string? _resultSummary;
    [ObservableProperty] private string? _tallyChangeLabel;

    public ObservableCollection<RolledDieViewModel> RolledDice { get; }
    public ObservableCollection<RolledDieViewModel> HostRolledDice { get; }

    public int TotalDice => BaseDice + PoolSpend;
    partial void OnPoolSpendChanged(int value) => OnPropertyChanged(nameof(TotalDice));
    partial void OnBaseDiceChanged(int value) => OnPropertyChanged(nameof(TotalDice));

    public event EventHandler? Closed;

    [RelayCommand]
    private void Roll()
    {
        var matrixResult = _dice.Roll(
            totalDiceCount: TotalDice,
            targetNumber: TargetNumber,
            baseDice: BaseDice,
            poolDice: PoolSpend,
            label: OperationLabel);

        // If the karma-reroll-ones checkbox is on AND the initial roll produced any 1s,
        // spend a karma pool point to re-roll them (SR3 core p.246, narrowed to ones).
        var rerollActuallyApplied = false;
        if (RerollOnes && matrixResult.OnesOnInitialRoll > 0)
        {
            matrixResult = _dice.RerollOnes(matrixResult);
            rerollActuallyApplied = true;
        }

        RolledDice.Clear();
        foreach (var d in matrixResult.Dice)
        {
            RolledDice.Add(new RolledDieViewModel
            {
                FinalValue = d.FinalValue,
                Exploded = d.Exploded,
                IsSuccess = d.IsSuccess(TargetNumber),
                IsOne = d.ShowsOneOnInitialRoll,
                Chain = string.Join(" + ", d.RawRolls),
            });
        }

        RollResult? hostResult = null;
        if (HostDice > 0)
        {
            hostResult = _dice.Roll(
                totalDiceCount: HostDice,
                targetNumber: HostTargetNumber,
                baseDice: HostDice,
                poolDice: 0,
                label: $"Host system test (TN {HostTargetNumber})");
            HostRolledDice.Clear();
            foreach (var d in hostResult.Dice)
            {
                HostRolledDice.Add(new RolledDieViewModel
                {
                    FinalValue = d.FinalValue,
                    Exploded = d.Exploded,
                    IsSuccess = d.IsSuccess(HostTargetNumber),
                    IsOne = d.ShowsOneOnInitialRoll,
                    Chain = string.Join(" + ", d.RawRolls),
                });
            }
            HostSuccessCount = hostResult.Successes;
        }
        else
        {
            HostSuccessCount = 0;
        }

        SuccessCount = matrixResult.Successes;
        Succeeded = matrixResult.Successes > HostSuccessCount;
        TallyDelta = Math.Max(0, HostSuccessCount - matrixResult.Successes)
            + Request.TallyModifierFromOperation;

        ResultSummary = matrixResult.IsCriticalFailure
            ? $"Critical failure — all {matrixResult.Dice.Count} dice rolled 1."
            : Succeeded
                ? $"{matrixResult.Successes} vs {HostSuccessCount} — SUCCESS"
                : $"{matrixResult.Successes} vs {HostSuccessCount} — FAIL";
        TallyChangeLabel = TallyDelta > 0
            ? $"Tally +{TallyDelta}"
            : "Tally +0";

        HasRolled = true;

        Outcome = new DiceRollOutcome
        {
            Accepted = true,
            PoolSpend = PoolSpend,
            RerollOnes = rerollActuallyApplied,
            RolledResult = matrixResult,
            OpposingSystemRoll = hostResult,
            TallyDelta = TallyDelta,
        };
    }

    [RelayCommand]
    private void Accept() => Closed?.Invoke(this, EventArgs.Empty);

    [RelayCommand]
    private void Cancel()
    {
        Outcome = new DiceRollOutcome { Accepted = false };
        Closed?.Invoke(this, EventArgs.Empty);
    }
}

public sealed class RolledDieViewModel
{
    public int FinalValue { get; init; }
    public bool Exploded { get; init; }
    public bool IsSuccess { get; init; }
    public bool IsOne { get; init; }
    public string Chain { get; init; } = "";
}
