using Avalonia.Controls;
using Avalonia.Input;
using OpenCardGame.CardMaker.ViewModels;

namespace OpenCardGame.CardMaker.Views;

public partial class LayersPanelView : UserControl
{
    public LayersPanelView()
    {
        InitializeComponent();
    }

    // Przesuwanie panelu (za nagłówek)
    private void LayersPanel_DragDelta(object? sender, VectorEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.LayersPanelX += e.Vector.X;
            vm.LayersPanelY += e.Vector.Y;
        }
    }

    // Zmiana rozmiaru panelu (za prawy dolny róg)
    private void LayersPanelResize_DragDelta(object? sender, VectorEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.LayersPanelWidth += e.Vector.X;
            vm.LayersPanelHeight += e.Vector.Y;

            // Opcjonalne blokady minimalnego rozmiaru, aby panel nie zniknął
            if (vm.LayersPanelWidth < 250) vm.LayersPanelWidth = 250;
            if (vm.LayersPanelHeight < 200) vm.LayersPanelHeight = 200;
        }
    }
}