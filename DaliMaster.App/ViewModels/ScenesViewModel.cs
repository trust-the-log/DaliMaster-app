using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DaliMaster.App.Services;
using DaliMaster.Core.Domain;

namespace DaliMaster.App.ViewModels;

public partial class SceneRow : ObservableObject
{
    public int Index { get; }
    public SceneRow(int index) { Index = index; }
    [ObservableProperty] private int _level = -1;     
    public string LevelText => Level < 0 ? "—" : Level.ToString();
    partial void OnLevelChanged(int value) => OnPropertyChanged(nameof(LevelText));
}

public partial class ScenesViewModel : ObservableObject
{
    private readonly AppSession _s;
    public ScenesViewModel(AppSession s, DevicesViewModel devices)
    { _s = s; Devices = devices.Devices; for (int i = 0; i < 16; i++) Scenes.Add(new SceneRow(i)); }

    public ObservableCollection<DaliDevice> Devices { get; }
    public ObservableCollection<SceneRow> Scenes { get; } = new();

    [ObservableProperty] private DaliDevice? _selectedDevice;
    [ObservableProperty] private int _storeLevel = 254;
    [ObservableProperty] private string _statusText = "";

    [RelayCommand]
    private async Task ReadAllAsync()
    {
        if (_s.Scenes is null || SelectedDevice is null) return;
        foreach (var row in Scenes)
            row.Level = await _s.Scenes.QueryLevelAsync(SelectedDevice.ShortAddress, row.Index);
        StatusText = Loc.I["scene_read"];
    }

    [RelayCommand]
    private async Task StoreAsync(SceneRow row)
    {
        if (_s.Scenes is null || SelectedDevice is null) return;
        await _s.Scenes.StoreAsync(SelectedDevice.ShortAddress, row.Index, StoreLevel);
        row.Level = StoreLevel;
        SelectedDevice.SceneLevels[row.Index] = StoreLevel;
        StatusText = Loc.I.F("scene_stored_fmt", row.Index, StoreLevel);
    }

    [RelayCommand]
    private async Task RecallAsync(SceneRow row)
    {
        if (_s.Scenes is null || SelectedDevice is null) return;
        await _s.Scenes.RecallAsync(SelectedDevice.ShortAddress, row.Index);
        StatusText = Loc.I.F("scene_recalled_fmt", row.Index);
    }

    [RelayCommand]
    private async Task RemoveAsync(SceneRow row)
    {
        if (_s.Scenes is null || SelectedDevice is null) return;
        await _s.Scenes.RemoveAsync(SelectedDevice.ShortAddress, row.Index);
        row.Level = -1;
        SelectedDevice.SceneLevels[row.Index] = -1;
        StatusText = Loc.I.F("scene_removed_fmt", row.Index);
    }
}
