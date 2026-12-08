using Avalonia.Controls;
using Avalonia.Input;
using GoblinApp.Models;
using GoblinApp.ViewModels;

namespace GoblinApp.Views;

public partial class GameView : UserControl
{
    public GameView()
    {
        InitializeComponent();
        Focusable = true;
        AttachedToVisualTree += (_, _) => Focus();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (DataContext is not GameViewModel vm) { return; }

        Direction? direction = e.Key switch
        {
            Key.W or Key.Up => Direction.Up,
            Key.S or Key.Down => Direction.Down,
            Key.A or Key.Left => Direction.Left,
            Key.D or Key.Right => Direction.Right,
            _ => null
        };

        if (direction is { } d)
        {
            vm.MoveCommand.Execute(d);
            e.Handled = true;
        }
    }
}