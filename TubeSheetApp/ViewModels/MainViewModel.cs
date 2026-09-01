using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using TubeSheetApp.Models;
using TubeSheetLib;

namespace TubeSheetApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private double _tubeOD = 25.4;
        public double TubeOD
        {
            get => _tubeOD;
            set { _tubeOD = value; OnPropertyChanged(); }
        }

        private double _pitch = 32.0;
        public double Pitch
        {
            get => _pitch;
            set { _pitch = value; OnPropertyChanged(); }
        }

        private double _tubeSheetDiameter = 600.0;
        public double TubeSheetDiameter
        {
            get => _tubeSheetDiameter;
            set { _tubeSheetDiameter = value; OnPropertyChanged(); }
        }

        private int _numberOfPasses = 2;
        public int NumberOfPasses
        {
            get => _numberOfPasses;
            set { _numberOfPasses = value; OnPropertyChanged(); }
        }

        private double _passPartitionWidth = 19.0;
        public double PassPartitionWidth
        {
            get => _passPartitionWidth;
            set { _passPartitionWidth = value; OnPropertyChanged(); }
        }

        private string _selectedPattern = "Triangular";
        public string SelectedPattern
        {
            get => _selectedPattern;
            set { _selectedPattern = value; OnPropertyChanged(); }
        }

        public string[] PatternOptions { get; } = { "Triangular", "RotatedTriangular", "Square", "RotatedSquare" };

        private double _shellID = 640.0;
        public double ShellID
        {
            get => _shellID;
            set { _shellID = value; OnPropertyChanged(); }
        }

        private double _tubeID = 22.1;
        public double TubeID
        {
            get => _tubeID;
            set { _tubeID = value; OnPropertyChanged(); }
        }

        private double _tubeLength = 6000.0;
        public double TubeLength
        {
            get => _tubeLength;
            set { _tubeLength = value; OnPropertyChanged(); }
        }

        private double _shellFluidDensity = 30.0;
        public double ShellFluidDensity
        {
            get => _shellFluidDensity;
            set { _shellFluidDensity = value; OnPropertyChanged(); }
        }

        private double _shellNozzleID = 150.0;
        public double ShellNozzleID
        {
            get => _shellNozzleID;
            set { _shellNozzleID = value; OnPropertyChanged(); }
        }

        private double _shellFluidFlowrate = 10.0;
        public double ShellFluidFlowrate
        {
            get => _shellFluidFlowrate;
            set { _shellFluidFlowrate = value; OnPropertyChanged(); }
        }

        private double _tubeFluidDensity = 850.0;
        public double TubeFluidDensity
        {
            get => _tubeFluidDensity;
            set { _tubeFluidDensity = value; OnPropertyChanged(); }
        }

        private double _tubeFluidFlowrate = 25.0;
        public double TubeFluidFlowrate
        {
            get => _tubeFluidFlowrate;
            set { _tubeFluidFlowrate = value; OnPropertyChanged(); }
        }

        private int _numberOfTubes;
        public int NumberOfTubes
        {
            get => _numberOfTubes;
            set { _numberOfTubes = value; OnPropertyChanged(); }
        }

        private double _ligamentEfficiency;
        public double LigamentEfficiency
        {
            get => _ligamentEfficiency;
            set { _ligamentEfficiency = value; OnPropertyChanged(); }
        }

        private double _pitchToODRatio;
        public double PitchToODRatio
        {
            get => _pitchToODRatio;
            set { _pitchToODRatio = value; OnPropertyChanged(); }
        }

        public ObservableCollection<CheckResultViewModel> CheckResults { get; } = new();

        private TubePosition[]? _tubePositions;
        public TubePosition[]? TubePositions
        {
            get => _tubePositions;
            set { _tubePositions = value; OnPropertyChanged(); }
        }

        private string _statusMessage = "Enter parameters and click Calculate.";
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public ICommand CalculateCommand { get; }

        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            Calculate();
        }

        private void Calculate()
        {
            try
            {
                var pattern = TubeSheetModel.ParsePattern(_selectedPattern);

                var tsInput = TubeSheetModel.CreateTubeSheetInput(
                    _tubeOD,
                    _pitch,
                    pattern,
                    _tubeSheetDiameter,
                    _passPartitionWidth,
                    _numberOfPasses);

                var bdInput = TubeSheetModel.CreateBundleDesignInput(
                    _shellID,
                    _tubeOD,
                    _tubeID,
                    _tubeLength,
                    _numberOfPasses,
                    _pitch,
                    _shellFluidDensity,
                    0.0,
                    _shellNozzleID,
                    _shellFluidFlowrate,
                    _tubeFluidDensity,
                    _tubeFluidFlowrate);

                var result = TubeSheetCalculator.calculate(tsInput, bdInput);

                NumberOfTubes = result.NumberOfTubes;
                LigamentEfficiency = result.EfficiencyEta;
                PitchToODRatio = result.PitchToODRatio;
                TubePositions = result.Tubes;

                CheckResults.Clear();
                foreach (var cr in result.CheckResults)
                {
                    CheckResults.Add(new CheckResultViewModel(cr));
                }

                StatusMessage = $"Calculated: {result.NumberOfTubes} tubes in {_selectedPattern} pattern.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Calculation error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusMessage = "Error – see dialog.";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
