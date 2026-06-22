using CommunityToolkit.Mvvm.ComponentModel;
namespace DaliMaster.Core.Domain;

public partial class DaliScene : ObservableObject
{
    public DaliScene(int index) { Index = index; Name = $"Scena {index}"; }
    public int Index { get; }
    [ObservableProperty] private string _name;
}
