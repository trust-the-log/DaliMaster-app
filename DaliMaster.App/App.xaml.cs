using System.Windows;
using DaliMaster.App.Services;
using DaliMaster.App.ViewModels;
using DaliMaster.App.Views;
using DaliMaster.Core.Abstractions;
using DaliMaster.Core.Services;
using DaliMaster.Transport;
using Microsoft.Extensions.DependencyInjection;

namespace DaliMaster.App;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var settings = AppSettings.Load();
        Loc.I.Set(settings.Language);

        var sc = new ServiceCollection();

        // Infrastruttura
        sc.AddSingleton(settings);
        sc.AddSingleton<ThemeService>();
        sc.AddSingleton<ILinkFactory, LinkFactory>();
        sc.AddSingleton<AppSession>();
        sc.AddSingleton<BackupService>();

        // ViewModels
        sc.AddSingleton<ConnectionViewModel>();
        sc.AddSingleton<DevicesViewModel>();
        sc.AddSingleton<CommissioningViewModel>();
        sc.AddSingleton<GroupsViewModel>();
        sc.AddSingleton<ScenesViewModel>();
        sc.AddSingleton<ConsoleViewModel>();
        sc.AddSingleton<MonitorViewModel>();
        sc.AddSingleton<LogViewModel>();
        sc.AddSingleton<OtaViewModel>();
        sc.AddSingleton<SettingsViewModel>();
        sc.AddSingleton<ShellViewModel>();

        Services = sc.BuildServiceProvider();

        var shell = new ShellWindow { DataContext = Services.GetRequiredService<ShellViewModel>() };
        Services.GetRequiredService<ThemeService>().Attach(shell, ThemeService.Parse(settings.Theme));
        shell.Show();
    }
}
