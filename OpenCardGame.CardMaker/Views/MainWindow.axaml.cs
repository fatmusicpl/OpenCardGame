using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;
using OpenCardGame.CardMaker.ViewModels;

namespace OpenCardGame.CardMaker.Views;

public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); }

    // Przeciąganie panelu właściwości
    private void PropsPanel_DragDelta(object? sender, VectorEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.PropsPanelX += e.Vector.X;
            vm.PropsPanelY += e.Vector.Y;
        }
    }

    // Przeciąganie panelu edycji graficznej
    private void GraphicPanel_DragDelta(object? sender, VectorEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.GraphicPanelX += e.Vector.X;
            vm.GraphicPanelY += e.Vector.Y;
        }
    }

    // Obsługa kliknięcia w nagłówek (rozwijanie/zwijanie panelu)
    private void Header_Tapped(object? sender, TappedEventArgs e)
    {
        if (sender is Control control && control.FindAncestorOfType<Expander>() is Expander expander)
        {
            expander.IsExpanded = !expander.IsExpanded;
            e.Handled = true;
        }
    }

    private void Canvas_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm) vm.ClearSelection();
    }

    // Wspólna metoda dla wszystkich Tapped (kliknięć)
    private void Element_Tapped(object? sender, TappedEventArgs e, CardElement element)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            bool isShiftPressed = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
            vm.SelectElement(element, isShiftPressed);
            e.Handled = true;
        }
    }

    // Przypisanie zdarzeń kliknięcia dla poszczególnych elementów
    private void NameThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.Name);
    private void IdThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.Id);
    private void ArtThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.Art);
    private void FooterThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.Footer);
    private void FactionThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.Faction);
    private void MaxWorkersThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.MaxWorkersIcon);
    // DODANO RAMKĘ:
    private void FrameThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.Frame);

    // Wspólna metoda dla wszystkich DragDelta (przeciągania)
    private void Element_DragDelta(Vector delta, CardElement draggedElement)
    {
        if (DataContext is not MainWindowViewModel vm || vm.SelectedCard == null) return;

        if (!vm.IsElementSelected(draggedElement))
        {
            vm.SelectElement(draggedElement, false);
        }

        if (vm.IsNameSelected) { vm.SelectedCard.NameX += delta.X; vm.SelectedCard.NameY += delta.Y; }
        if (vm.IsIdSelected) { vm.SelectedCard.IdX += delta.X; vm.SelectedCard.IdY += delta.Y; }
        if (vm.IsArtSelected) { vm.SelectedCard.ArtX += delta.X; vm.SelectedCard.ArtY += delta.Y; }
        if (vm.IsFooterSelected) { vm.SelectedCard.FooterX += delta.X; vm.SelectedCard.FooterY += delta.Y; }
        if (vm.IsFactionSelected) { vm.SelectedCard.FactionX += delta.X; vm.SelectedCard.FactionY += delta.Y; }
        if (vm.IsMaxWorkersIconSelected) { vm.SelectedCard.MaxWorkersX += delta.X; vm.SelectedCard.MaxWorkersY += delta.Y; }
        // DODANO RAMKĘ:
        if (vm.IsFrameSelected) { vm.SelectedCard.FrameX += delta.X; vm.SelectedCard.FrameY += delta.Y; }
    }

    // Przypisanie zdarzeń przeciągania dla poszczególnych elementów
    private void NameThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.Name);
    private void IdThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.Id);
    private void ArtThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.Art);
    private void FooterThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.Footer);
    private void FactionThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.Faction);
    private void MaxWorkersThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.MaxWorkersIcon);
    // DODANO RAMKĘ:
    private void FrameThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.Frame);

    // Zmiana rozmiaru Panelu Właściwości
    private void PropsPanelResize_DragDelta(object? sender, VectorEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.PropsPanelWidth = Math.Max(250, vm.PropsPanelWidth + e.Vector.X);
            vm.PropsPanelHeight = Math.Max(150, vm.PropsPanelHeight + e.Vector.Y);
        }
    }

    // Zmiana rozmiaru Panelu Edycji Graficznej
    private void GraphicPanelResize_DragDelta(object? sender, VectorEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.GraphicPanelWidth = Math.Max(250, vm.GraphicPanelWidth + e.Vector.X);
            vm.GraphicPanelHeight = Math.Max(150, vm.GraphicPanelHeight + e.Vector.Y);
        }
    }
}