using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using DaliMaster.App.Services;

namespace DaliMaster.App.ViewModels;

public partial class NavPage : ObservableObject
{
    public string Key { get; }
    public string Glyph { get; }
    public object Content { get; }
    [ObservableProperty] private string _title;

    public NavPage(string key, string glyph, object content)
    { Key = key; Glyph = glyph; Content = content; _title = Loc.I[key]; }
}

public partial class ShellViewModel : ObservableObject
{
    public AppSession Session { get; }
    public ConnectionViewModel Connection { get; }
    public ObservableCollection<NavPage> Pages { get; } = new();

    [ObservableProperty] private NavPage? _current;

    public ShellViewModel(
        AppSession session, ConnectionViewModel connection,
        DevicesViewModel devices, CommissioningViewModel commissioning, GroupsViewModel groups,
        ScenesViewModel scenes, ConsoleViewModel console, MonitorViewModel monitor,
        LogViewModel log, OtaViewModel ota, SettingsViewModel settings)
    {
        Session = session;
        Connection = connection;

        Pages.Add(new NavPage("nav_devices", "\uE7F4", devices));
        Pages.Add(new NavPage("nav_commissioning", "\uE9F5", commissioning));
        Pages.Add(new NavPage("nav_groups", "\uE902", groups));
        Pages.Add(new NavPage("nav_scenes", "\uE7B5", scenes));
        Pages.Add(new NavPage("nav_console", "\uE756", console));
        Pages.Add(new NavPage("nav_monitor", "\uE9D9", monitor));
        Pages.Add(new NavPage("nav_log", "\uE7C3", log));
        Pages.Add(new NavPage("nav_ota", "\uE895", ota));
        Pages.Add(new NavPage("nav_settings", "\uE713", settings));

        Current = Pages[0];

        Loc.I.Changed += (_, _) => { foreach (var p in Pages) p.Title = Loc.I[p.Key]; };
    }
}
