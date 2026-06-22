using CommunityToolkit.Mvvm.ComponentModel;
namespace DaliMaster.Core.Domain;

public partial class DaliGroup : ObservableObject
{
    public DaliGroup(int index) { Index = index; Name = $"Gruppo {index}"; }
    public int Index { get; }
    [ObservableProperty] private string _name;
}
