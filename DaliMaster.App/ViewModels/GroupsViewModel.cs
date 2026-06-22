using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DaliMaster.App.Services;
using DaliMaster.Core.Domain;

namespace DaliMaster.App.ViewModels;

public partial class GroupBit : ObservableObject
{
    private readonly Func<int, bool, Task> _apply;
    public int Index { get; }
    public GroupBit(int index, bool member, Func<int, bool, Task> apply)
    { Index = index; _isMember = member; _apply = apply; }
    [ObservableProperty] private bool _isMember;
    partial void OnIsMemberChanged(bool value) => _ = _apply(Index, value);
}

public partial class GroupsViewModel : ObservableObject
{
    private readonly AppSession _s;
    private bool _loading;

    public GroupsViewModel(AppSession s, DevicesViewModel devices)
    { _s = s; Devices = devices.Devices; }

    public ObservableCollection<DaliDevice> Devices { get; }
    public ObservableCollection<GroupBit> Bits { get; } = new();

    [ObservableProperty] private DaliDevice? _selectedDevice;
    [ObservableProperty] private string _statusText = "";

    partial void OnSelectedDeviceChanged(DaliDevice? value) => _ = LoadAsync();

    [RelayCommand]
    private async Task LoadAsync()
    {
        Bits.Clear();
        if (_s.Groups is null || SelectedDevice is null) return;
        _loading = true;
        var m = await _s.Groups.ReadMembershipAsync(SelectedDevice.ShortAddress);
        for (int g = 0; g < 16; g++)
        {
            SelectedDevice.Groups[g] = m[g];
            Bits.Add(new GroupBit(g, m[g], ApplyAsync));
        }
        _loading = false;
        StatusText = Loc.I["grp_read"];
    }

    private async Task ApplyAsync(int group, bool member)
    {
        if (_loading || _s.Groups is null || SelectedDevice is null) return;
        await _s.Groups.SetAsync(SelectedDevice.ShortAddress, group, member);
        SelectedDevice.Groups[group] = member;
        StatusText = Loc.I.F("grp_set_fmt", group, member ? Loc.I["grp_added"] : Loc.I["grp_removed"]);
    }
}
