// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: WPF view model for tubesheet layout inputs, results and DXF export.

using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using Tracciatura.App.Mvvm;
using Tracciatura.Domain;
using Tracciatura.Infrastructure;

namespace Tracciatura.App.ViewModels;

/// <summary>
/// Drives the single window: it holds tubesheet geometry, calls the F# facade
/// and writes the DXF selected by the operator.
/// </summary>
public sealed class MainViewModel : ObservableObject
{
    private static readonly DomainConfiguration DefaultConfiguration =
        DomainApi.GetDefaultConfiguration();

    public MainViewModel()
    {
        CalculateCommand = new RelayCommand(Calculate);
        ExportDxfCommand = new RelayCommand(ExportDxf);
    }

    public IReadOnlyList<string> PatternOptions { get; } =
        ["TEMA 30", "TEMA 60", "TEMA 45", "TEMA 90", "Diamond"];

    private string _name = DefaultConfiguration.Defaults.Name;
    public string Name
    {
        get => _name;
        set { if (SetProperty(ref _name, value)) InvalidateResult(); }
    }

    private double _outerDiameter = DefaultConfiguration.Defaults.OuterDiameter;
    public double OuterDiameter
    {
        get => _outerDiameter;
        set { if (SetProperty(ref _outerDiameter, value)) InvalidateResult(); }
    }

    private double _edgeClearance = DefaultConfiguration.Defaults.EdgeClearance;
    public double EdgeClearance
    {
        get => _edgeClearance;
        set { if (SetProperty(ref _edgeClearance, value)) InvalidateResult(); }
    }

    private double _holeDiameter = DefaultConfiguration.Defaults.HoleDiameter;
    public double HoleDiameter
    {
        get => _holeDiameter;
        set { if (SetProperty(ref _holeDiameter, value)) InvalidateResult(); }
    }

    private double _pitch = DefaultConfiguration.Defaults.Pitch;
    public double Pitch
    {
        get => _pitch;
        set { if (SetProperty(ref _pitch, value)) InvalidateResult(); }
    }

    private double _majorDiagonal = DefaultConfiguration.Defaults.MajorDiagonal;
    public double MajorDiagonal
    {
        get => _majorDiagonal;
        set { if (SetProperty(ref _majorDiagonal, value)) InvalidateResult(); }
    }

    private double _minorDiagonal = DefaultConfiguration.Defaults.MinorDiagonal;
    public double MinorDiagonal
    {
        get => _minorDiagonal;
        set { if (SetProperty(ref _minorDiagonal, value)) InvalidateResult(); }
    }

    private string _selectedPattern = DefaultConfiguration.Options.Pattern;
    public string SelectedPattern
    {
        get => _selectedPattern;
        set { if (SetProperty(ref _selectedPattern, value)) InvalidateResult(); }
    }

    private string _exportPath = DefaultConfiguration.Paths.DrawingPath;
    public string ExportPath
    {
        get => _exportPath;
        set => SetProperty(ref _exportPath, value);
    }

    private bool _hasResult;
    public bool HasResult
    {
        get => _hasResult;
        private set => SetProperty(ref _hasResult, value);
    }

    private string _summary = string.Empty;
    public string Summary
    {
        get => _summary;
        private set => SetProperty(ref _summary, value);
    }

    private int _holeCount;
    public int HoleCount
    {
        get => _holeCount;
        private set => SetProperty(ref _holeCount, value);
    }

    private double _usableRadius;
    public double UsableRadius
    {
        get => _usableRadius;
        private set => SetProperty(ref _usableRadius, value);
    }

    public ObservableCollection<HolePositionResult> Holes { get; } = new();
    public ObservableCollection<string> Errors { get; } = new();

    private bool _hasErrors;
    public bool HasErrors
    {
        get => _hasErrors;
        private set => SetProperty(ref _hasErrors, value);
    }

    private string _exportMessage = string.Empty;
    public string ExportMessage
    {
        get => _exportMessage;
        private set => SetProperty(ref _exportMessage, value);
    }

    private string _lastDxfText = string.Empty;

    public ICommand CalculateCommand { get; }
    public ICommand ExportDxfCommand { get; }

    private void Calculate()
    {
        TubesheetLayoutResult result = RunLayout();
        Publish(result);
    }

    private TubesheetLayoutResult RunLayout() =>
        DomainApi.Run(
            Name,
            OuterDiameter,
            EdgeClearance,
            HoleDiameter,
            Pitch,
            MajorDiagonal,
            MinorDiagonal,
            SelectedPattern);

    private void Publish(TubesheetLayoutResult result)
    {
        Holes.Clear();
        foreach (HolePositionResult hole in result.Holes)
            Holes.Add(hole);

        Errors.Clear();
        foreach (string error in result.Errors)
            Errors.Add(error);

        HasErrors = result.Errors.Length > 0;
        Summary = result.Summary;
        HoleCount = result.HoleCount;
        UsableRadius = result.UsableRadius;
        _lastDxfText = result.DxfText;
        HasResult = result.IsSuccess;
    }

    private void ExportDxf()
    {
        TubesheetLayoutResult result = RunLayout();
        Publish(result);

        if (!result.IsSuccess)
        {
            ExportMessage = "DXF export skipped because validation failed.";
            return;
        }

        string? directory = Path.GetDirectoryName(ExportPath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        File.WriteAllText(ExportPath, _lastDxfText);
        ExportMessage = $"DXF exported to {ExportPath}";
    }

    private void InvalidateResult()
    {
        if (!HasResult && !HasErrors)
            return;

        HasResult = false;
        HasErrors = false;
        HoleCount = 0;
        UsableRadius = 0.0;
        _lastDxfText = string.Empty;
        ExportMessage = string.Empty;
        Holes.Clear();
        Errors.Clear();
        Summary = string.Empty;
    }
}