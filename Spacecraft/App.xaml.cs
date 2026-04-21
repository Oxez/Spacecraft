using System.Windows;
using Spacecraft.Core.CommandConsole.Presentation;
using Spacecraft.Framework.SpaceDI;

namespace Spacecraft;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        Space.Create("core");
        var controller = Space.Resolve<CommandConsoleController>("core");
        var window = new MainWindow(controller);
        window.Show();
    }
}
