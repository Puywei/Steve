using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Steve.UI.Views;

namespace Steve.UI;

public partial class UIApplication : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

        this.AttachDevTools();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}