using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using OpenCardGame.CardMaker.ViewModels;

namespace OpenCardGame.CardMaker.Views;

public partial class CardPreviewView : UserControl
{
    public CardPreviewView() { InitializeComponent(); }

    private void Canvas_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm) vm.ClearSelection();
    }

    private void Element_Tapped(object? sender, TappedEventArgs e, CardElement element)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            bool isShiftPressed = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
            vm.SelectElement(element, isShiftPressed);
            e.Handled = true;
        }
    }

    private void FrameThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.Frame);
    private void TitleBoxThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.TitleBox);
    private void ArtThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.Art);
    private void FactionThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.Faction);
    private void MaxWorkersThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.MaxWorkersIcon);
    private void NameThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.Name);
    private void IdThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.Id);
    private void FooterThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.Footer);

    private void Element_DragDelta(Vector delta, CardElement draggedElement)
    {
        if (DataContext is not MainWindowViewModel vm || vm.SelectedCard == null) return;
        if (!vm.IsElementSelected(draggedElement)) vm.SelectElement(draggedElement, false);

        if (vm.IsFrameSelected) { vm.SelectedCard.FrameX += delta.X; vm.SelectedCard.FrameY += delta.Y; }
        if (vm.IsTitleBoxSelected) { vm.SelectedCard.TitleBoxX += delta.X; vm.SelectedCard.TitleBoxY += delta.Y; }
        if (vm.IsArtSelected) { vm.SelectedCard.ArtX += delta.X; vm.SelectedCard.ArtY += delta.Y; }
        if (vm.IsFactionSelected) { vm.SelectedCard.FactionX += delta.X; vm.SelectedCard.FactionY += delta.Y; }
        if (vm.IsMaxWorkersIconSelected) { vm.SelectedCard.MaxWorkersX += delta.X; vm.SelectedCard.MaxWorkersY += delta.Y; }
        if (vm.IsNameSelected) { vm.SelectedCard.NameX += delta.X; vm.SelectedCard.NameY += delta.Y; }
        if (vm.IsIdSelected) { vm.SelectedCard.IdX += delta.X; vm.SelectedCard.IdY += delta.Y; }
        if (vm.IsFooterSelected) { vm.SelectedCard.FooterX += delta.X; vm.SelectedCard.FooterY += delta.Y; }
    }

    private void FrameThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.Frame);
    private void TitleBoxThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.TitleBox);
    private void ArtThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.Art);
    private void FactionThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.Faction);
    private void MaxWorkersThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.MaxWorkersIcon);
    private void NameThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.Name);
    private void IdThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.Id);
    private void FooterThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(e.Vector, CardElement.Footer);
}