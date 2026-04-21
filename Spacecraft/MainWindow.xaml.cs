using System.Windows;
using Spacecraft.Core.CommandConsole.Presentation;

namespace Spacecraft;

public partial class MainWindow : Window
{
    public MainWindow(CommandConsoleController controller)
    {
        InitializeComponent();
        DataContext = controller;
    }
}
