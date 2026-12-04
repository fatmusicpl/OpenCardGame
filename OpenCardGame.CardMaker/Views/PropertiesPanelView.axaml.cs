using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;
using OpenCardGame.CardMaker.ViewModels;

namespace OpenCardGame.CardMaker.Views;

public partial class PropertiesPanelView : UserControl
{
    public PropertiesPanelView() { InitializeComponent(); }

    private void PropsPanel_DragDelta(object? sender, VectorEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm) { vm.PropsPanelX += e.Vector.X; vm.PropsPanelY += e.Vector.Y; }
    }

    private void PropsPanelResize_DragDelta(object? sender, VectorEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.PropsPanelWidth = Math.Max(250, vm.PropsPanelWidth + e.Vector.X);
            vm.PropsPanelHeight = Math.Max(150, vm.PropsPanelHeight + e.Vector.Y);
        }
    }

    private void Header_Tapped(object? sender, TappedEventArgs e)
    {
        if (sender is Control control && control.FindAncestorOfType<Expander>() is Expander expander)
        {
            expander.IsExpanded = !expander.IsExpanded;
            e.Handled = true;
        }
    }
}