using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using OpenCardGame.CardMaker.ViewModels;
using OpenCardGame.Core;
using OpenCardGame.Core.Models;

namespace OpenCardGame.CardMaker.Views;

public partial class CardPreviewView : UserControl
{
    // Pola do obsługi przeciągania
    private Point _startPointerPosition;
    private double _startX;
    private double _startY;
    private BackgroundLayer? _draggedLayer;

    // Referencje do śledzenia zmian
    private MainWindowViewModel? _viewModel;
    private Card? _currentCard;

    public CardPreviewView()
    {
        InitializeComponent();

        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (_viewModel != null)
        {
            _viewModel.PropertyChanged -= ViewModel_PropertyChanged;
        }

        _viewModel = DataContext as MainWindowViewModel;

        if (_viewModel != null)
        {
            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
            UpdateSelectedCard();
        }
    }

    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainWindowViewModel.SelectedCard))
        {
            UpdateSelectedCard();
        }
    }

    private void UpdateSelectedCard()
    {
        if (_currentCard != null)
        {
            _currentCard.BackgroundLayers.CollectionChanged -= BackgroundLayers_CollectionChanged;
        }

        _currentCard = _viewModel?.SelectedCard;

        if (_currentCard != null)
        {
            _currentCard.BackgroundLayers.CollectionChanged += BackgroundLayers_CollectionChanged;
        }

        RefreshBackgrounds();
    }

    private void BackgroundLayers_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RefreshBackgrounds();
    }

    private void RefreshBackgrounds()
    {
        // 1. Usuwamy stare obrazki tła z Canvasu (rozpoznajemy je po Tag)
        var toRemove = MainCanvas.Children.OfType<Image>().Where(img => img.Tag?.ToString() == "bg-layer").ToList();
        foreach (var img in toRemove)
        {
            MainCanvas.Children.Remove(img);
        }

        if (_currentCard == null) return;

        // 2. Dodajemy nowe obrazki bezpośrednio do Canvasu
        foreach (var layer in _currentCard.BackgroundLayers)
        {
            var img = new Image
            {
                Stretch = Stretch.Fill,
                Tag = "bg-layer",
                DataContext = layer
            };

            // Bindowanie źródła obrazka
            img.Bind(Image.SourceProperty, new Binding(nameof(BackgroundLayer.ImagePath))
            {
                Converter = Application.Current!.FindResource("BackgroundNameToBitmapConverter") as IValueConverter
            });

            // Bindowanie pozycji i rozmiaru
            img.Bind(Canvas.LeftProperty, new Binding(nameof(BackgroundLayer.X)));
            img.Bind(Canvas.TopProperty, new Binding(nameof(BackgroundLayer.Y)));
            img.Bind(WidthProperty, new Binding(nameof(BackgroundLayer.Width)));
            img.Bind(HeightProperty, new Binding(nameof(BackgroundLayer.Height)));

            // Bindowanie ZIndex - teraz każdy obrazek jest niezależny!
            img.Bind(Panel.ZIndexProperty, new Binding(nameof(BackgroundLayer.ZIndex)));

            // Podpinamy zdarzenia myszy
            img.PointerPressed += OnBackgroundPointerPressed;
            img.PointerMoved += OnBackgroundPointerMoved;
            img.PointerReleased += OnBackgroundPointerReleased;

            MainCanvas.Children.Add(img);
        }
    }

    // --- METODY PRZECIĄGANIA ---
    private void OnBackgroundPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Image image && image.DataContext is BackgroundLayer layer)
        {
            // Używamy MainCanvas zamiast this!
            _startPointerPosition = e.GetPosition(MainCanvas);
            _startX = layer.X;
            _startY = layer.Y;
            _draggedLayer = layer;

            e.Pointer.Capture(image);
            e.Handled = true;
        }
    }

    private void OnBackgroundPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_draggedLayer != null)
        {
            // Używamy MainCanvas zamiast this!
            var currentPosition = e.GetPosition(MainCanvas);
            var delta = currentPosition - _startPointerPosition;

            _draggedLayer.X = _startX + delta.X;
            _draggedLayer.Y = _startY + delta.Y;

            e.Handled = true;
        }
    }
    private void OnBackgroundPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_draggedLayer != null)
        {
            _draggedLayer = null;
            e.Pointer.Capture(null);
            e.Handled = true;
        }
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

    private void FrameThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.Frame);

    private void TitleBoxThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.TitleBox);

    private void ArtThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.Art);

    private void FactionThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.Faction);

    private void MaxWorkersThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.MaxWorkersIcon);

    private void NameThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.Name);

    private void IdThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.Id);

    private void FooterThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.Footer);

    private void CardTypeThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.CardTypeIcon);

    private void InitiativeCostThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.InitiativeCostIcon);

    private void ProductionThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.ProductionIcon);

    // --- PRZESUWANIE ELEMENTÓW ---
    // Zmieniono sygnaturę - dodano object? sender
    private void Element_DragDelta(object? sender, Vector delta, CardElement draggedElement)
    {
        if (DataContext is not MainWindowViewModel vm || vm.SelectedCard == null)
            return;

        // 1. OBLICZANIE SKALI VIEWBOX
        double scaleX = 1.0;
        double scaleY = 1.0;

        if (sender is Control control)
        {
            var viewbox = control.FindAncestorOfType<Viewbox>();
            if (viewbox != null && viewbox.Bounds.Width > 0 && viewbox.Bounds.Height > 0)
            {
                // Bazowy rozmiar karty to 300x420
                scaleX = 300.0 / viewbox.Bounds.Width;
                scaleY = 420.0 / viewbox.Bounds.Height;
            }
        }

        // Skorygowana delta
        Vector scaledDelta = new Vector(delta.X * scaleX, delta.Y * scaleY);

        CardElement target = CardElement.None;
        if (vm.IsFrameSelected) target = CardElement.Frame;
        else if (vm.IsTitleBoxSelected) target = CardElement.TitleBox;
        else if (vm.IsArtSelected) target = CardElement.Art;
        else if (vm.IsFactionSelected) target = CardElement.Faction;
        else if (vm.IsMaxWorkersIconSelected) target = CardElement.MaxWorkersIcon;
        else if (vm.IsInitiativeCostIconSelected) target = CardElement.InitiativeCostIcon;
        else if (vm.IsProductionIconSelected) target = CardElement.ProductionIcon;
        else if (vm.IsCardTypeIconSelected) target = CardElement.CardTypeIcon;
        else if (vm.IsNameSelected) target = CardElement.Name;
        else if (vm.IsIdSelected) target = CardElement.Id;
        else if (vm.IsFooterSelected) target = CardElement.Footer;
        else if (vm.IsAuthorSelected) target = CardElement.Author;

        if (target == CardElement.None) return;

        double cardWidth = 300;
        double cardHeight = 420;

        switch (target)
        {
            case CardElement.Frame:
                vm.SelectedCard.FrameX = Math.Clamp(vm.SelectedCard.FrameX + scaledDelta.X, 0, Math.Max(0, cardWidth - vm.SelectedCard.FrameWidth));
                vm.SelectedCard.FrameY = Math.Clamp(vm.SelectedCard.FrameY + scaledDelta.Y, 0, Math.Max(0, cardHeight - vm.SelectedCard.FrameHeight));
                break;
            case CardElement.Art:
                vm.SelectedCard.ArtX = Math.Clamp(vm.SelectedCard.ArtX + scaledDelta.X, 0, Math.Max(0, cardWidth - vm.SelectedCard.ArtWidth));
                vm.SelectedCard.ArtY = Math.Clamp(vm.SelectedCard.ArtY + scaledDelta.Y, 0, Math.Max(0, cardHeight - vm.SelectedCard.ArtHeight));
                break;
            case CardElement.Faction:
                vm.SelectedCard.FactionX = Math.Clamp(vm.SelectedCard.FactionX + scaledDelta.X, 0, Math.Max(0, cardWidth - vm.SelectedCard.FactionWidth));
                vm.SelectedCard.FactionY = Math.Clamp(vm.SelectedCard.FactionY + scaledDelta.Y, 0, Math.Max(0, cardHeight - vm.SelectedCard.FactionHeight));
                break;
            case CardElement.MaxWorkersIcon:
                vm.SelectedCard.MaxWorkersX = Math.Clamp(vm.SelectedCard.MaxWorkersX + scaledDelta.X, 0, Math.Max(0, cardWidth - vm.SelectedCard.MaxWorkersWidth));
                vm.SelectedCard.MaxWorkersY = Math.Clamp(vm.SelectedCard.MaxWorkersY + scaledDelta.Y, 0, Math.Max(0, cardHeight - vm.SelectedCard.MaxWorkersHeight));
                break;
            case CardElement.InitiativeCostIcon:
                vm.SelectedCard.CostX = Math.Clamp(vm.SelectedCard.CostX + scaledDelta.X, 0, Math.Max(0, cardWidth - vm.SelectedCard.CostWidth));
                vm.SelectedCard.CostY = Math.Clamp(vm.SelectedCard.CostY + scaledDelta.Y, 0, Math.Max(0, cardHeight - vm.SelectedCard.CostHeight));
                break;
            case CardElement.ProductionIcon:
                vm.SelectedCard.ProductionX = Math.Clamp(vm.SelectedCard.ProductionX + scaledDelta.X, 0, Math.Max(0, cardWidth - vm.SelectedCard.ProductionWidth));
                vm.SelectedCard.ProductionY = Math.Clamp(vm.SelectedCard.ProductionY + scaledDelta.Y, 0, Math.Max(0, cardHeight - vm.SelectedCard.ProductionHeight));
                break;
            case CardElement.CardTypeIcon:
                vm.SelectedCard.CardTypeX = Math.Clamp(vm.SelectedCard.CardTypeX + scaledDelta.X, 0, Math.Max(0, cardWidth - vm.SelectedCard.CardTypeWidth));
                vm.SelectedCard.CardTypeY = Math.Clamp(vm.SelectedCard.CardTypeY + scaledDelta.Y, 0, Math.Max(0, cardHeight - vm.SelectedCard.CardTypeHeight));
                break;
            case CardElement.Name:
                vm.SelectedCard.NameX = Math.Clamp(vm.SelectedCard.NameX + scaledDelta.X, 0, Math.Max(0, cardWidth - 220));
                vm.SelectedCard.NameY = Math.Clamp(vm.SelectedCard.NameY + scaledDelta.Y, 0, Math.Max(0, cardHeight - 35));
                break;
            case CardElement.Id:
                vm.SelectedCard.IdX = Math.Clamp(vm.SelectedCard.IdX + scaledDelta.X, 0, Math.Max(0, cardWidth - 100));
                vm.SelectedCard.IdY = Math.Clamp(vm.SelectedCard.IdY + scaledDelta.Y, 0, Math.Max(0, cardHeight - 20));
                break;
            case CardElement.Footer:
                vm.SelectedCard.FooterX = Math.Clamp(vm.SelectedCard.FooterX + scaledDelta.X, 0, Math.Max(0, cardWidth - 230));
                vm.SelectedCard.FooterY = Math.Clamp(vm.SelectedCard.FooterY + scaledDelta.Y, 0, Math.Max(0, cardHeight - 80));
                break;
            case CardElement.TitleBox:
                vm.SelectedCard.TitleBoxX = Math.Clamp(vm.SelectedCard.TitleBoxX + scaledDelta.X, 0, Math.Max(0, cardWidth - vm.SelectedCard.TitleBoxWidth));
                vm.SelectedCard.TitleBoxY = Math.Clamp(vm.SelectedCard.TitleBoxY + scaledDelta.Y, 0, Math.Max(0, cardHeight - vm.SelectedCard.TitleBoxHeight));
                break;
            case CardElement.Author:
                vm.SelectedCard.AuthorX = Math.Clamp(vm.SelectedCard.AuthorX + scaledDelta.X, 0, Math.Max(0, cardWidth - 150));
                vm.SelectedCard.AuthorY = Math.Clamp(vm.SelectedCard.AuthorY + scaledDelta.Y, 0, Math.Max(0, cardHeight - 20));
                break;
        }
    }

    private void FrameThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(sender, e.Vector, CardElement.Frame);
    private void TitleBoxThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(sender, e.Vector, CardElement.TitleBox);
    private void ArtThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(sender, e.Vector, CardElement.Art);
    private void FactionThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(sender, e.Vector, CardElement.Faction);
    private void MaxWorkersThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(sender, e.Vector, CardElement.MaxWorkersIcon);
    private void NameThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(sender, e.Vector, CardElement.Name);
    private void IdThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(sender, e.Vector, CardElement.Id);
    private void FooterThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(sender, e.Vector, CardElement.Footer);
    private void InitiativeCostThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(sender, e.Vector, CardElement.InitiativeCostIcon);
    private void ProductionThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(sender, e.Vector, CardElement.ProductionIcon);
    private void CardTypeThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(sender, e.Vector, CardElement.CardTypeIcon);
    private void AuthorThumb_DragDelta(object? sender, VectorEventArgs e) => Element_DragDelta(sender, e.Vector, CardElement.Author);
    private void AuthorThumb_Tapped(object? sender, TappedEventArgs e) => Element_Tapped(sender, e, CardElement.Author);
}