using CommunityToolkit.Mvvm.ComponentModel;
using GoblinApp.Models;

namespace GoblinApp.ViewModels;

public partial class CellViewModel : ViewModelBase
{
    public Field Field { get; }

    [ObservableProperty]
    public partial string Display { get; set; }

    public CellViewModel(Field field)
    {
        Field = field;
        Display = ComputeDisplay();
    }

    public void Refresh()
    {
        Display = ComputeDisplay();
    }

    private string ComputeDisplay()
    {
        var pushable = Field.Pushable;
        var collectible = Field.Collectible;

        if (pushable is Goblin) { return "G"; }
        if (pushable is Boulder) { return "R"; }
        if (pushable is Wall) { return "#"; }
        if (collectible is Treasure) { return "T"; }

        return "";
    }
}