using System.Windows;
using Wpf.Ui.Appearance;

namespace DaliMaster.App.Services;

public enum AppThemeMode { Auto, Light, Dark }

public sealed class ThemeService
{
    private Window? _window;
    public AppThemeMode Mode { get; private set; } = AppThemeMode.Auto;

    public void Attach(Window window, AppThemeMode mode)
    {
        _window = window;
        Apply(mode);
    }

    public void Apply(AppThemeMode mode)
    {
        Mode = mode;
        if (_window is null) return;

        if (mode == AppThemeMode.Auto)
        {
            SystemThemeWatcher.Watch(_window);
        }
        else
        {
            SystemThemeWatcher.UnWatch(_window);
            ApplicationThemeManager.Apply(
                mode == AppThemeMode.Dark ? ApplicationTheme.Dark : ApplicationTheme.Light);
        }
    }

    public static AppThemeMode Parse(string s) => s switch
    {
        "light" => AppThemeMode.Light,
        "dark"  => AppThemeMode.Dark,
        _       => AppThemeMode.Auto,
    };

    public static string ToKey(AppThemeMode m) => m switch
    {
        AppThemeMode.Light => "light",
        AppThemeMode.Dark  => "dark",
        _                  => "auto",
    };
}
