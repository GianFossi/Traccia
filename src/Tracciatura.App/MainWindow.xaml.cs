// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: WPF main window composition for binding the tubesheet layout view model.

using System.Windows;
using Tracciatura.App.ViewModels;

namespace Tracciatura.App;

/// <summary>
/// The single window of the shell. It holds no logic: the view model owns the
/// state and the command, and every field is bound in XAML.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
