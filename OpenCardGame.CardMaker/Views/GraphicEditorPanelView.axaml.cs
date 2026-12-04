using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;
using OpenCardGame.CardMaker.ViewModels;

namespace OpenCardGame.CardMaker.Views;

public partial class GraphicEditorPanelView : UserControl
{
    public GraphicEditorPanelView() { InitializeComponent(); }

    private void GraphicPanel_DragDelta(object? sender, VectorEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm) { vm.GraphicPanelX += e.Vector.X; vm.GraphicPanelY += e.Vector.Y; }
    }

    private void GraphicPanelResize_DragDelta(object? sender, VectorEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.GraphicPanelWidth = Math.Max(250, vm.GraphicPanelWidth + e.Vector.X);
            vm.GraphicPanelHeight = Math.Max(150, vm.GraphicPanelHeight + e.Vector.Y);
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