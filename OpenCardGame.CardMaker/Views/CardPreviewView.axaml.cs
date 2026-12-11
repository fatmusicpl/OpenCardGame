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
            _startPointerPosition = e.GetPosition(this);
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
            var currentPosition = e.GetPosition(this);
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

    private void CardTypeThumb_DragDelta(object? sender, VectorEventArgs e) =>
    Element_DragDelta(e.Vector, CardElement.CardTypeIcon);

    private void CardTypeThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.CardTypeIcon);

    // --- PRZESUWANIE ELEMENTÓW ---
    private void Element_DragDelta(Vector delta, CardElement draggedElement)
    {
        if (DataContext is not MainWindowViewModel vm || vm.SelectedCard == null)
            return;

        if (!vm.IsElementSelected(draggedElement))
            vm.SelectElement(draggedElement, false);

        if (vm.IsFrameSelected)
        {
            vm.SelectedCard.FrameX += delta.X;
            vm.SelectedCard.FrameY += delta.Y;
        }

        if (vm.IsTitleBoxSelected)
        {
            vm.SelectedCard.TitleBoxX += delta.X;
            vm.SelectedCard.TitleBoxY += delta.Y;
        }

        if (vm.IsArtSelected)
        {
            vm.SelectedCard.ArtX += delta.X;
            vm.SelectedCard.ArtY += delta.Y;
        }

        if (vm.IsFactionSelected)
        {
            vm.SelectedCard.FactionX += delta.X;
            vm.SelectedCard.FactionY += delta.Y;
        }

        if (vm.IsMaxWorkersIconSelected)
        {
            vm.SelectedCard.MaxWorkersX += delta.X;
            vm.SelectedCard.MaxWorkersY += delta.Y;
        }

        if (vm.IsNameSelected)
        {
            vm.SelectedCard.NameX += delta.X;
            vm.SelectedCard.NameY += delta.Y;
        }

        if (vm.IsIdSelected)
        {
            vm.SelectedCard.IdX += delta.X;
            vm.SelectedCard.IdY += delta.Y;
        }

        if (vm.IsFooterSelected)
        {
            vm.SelectedCard.FooterX += delta.X;
            vm.SelectedCard.FooterY += delta.Y;
        }

        if (vm.IsInitiativeCostIconSelected)
        {
            vm.SelectedCard.CostX += delta.X;
            vm.SelectedCard.CostY += delta.Y;
        }
        if (vm.IsProductionIconSelected)
        {
            vm.SelectedCard.ProductionX += delta.X;
            vm.SelectedCard.ProductionY += delta.Y;
        }
        if (vm.IsCardTypeIconSelected)
        {
            vm.SelectedCard.CardTypeX += delta.X;
            vm.SelectedCard.CardTypeY += delta.Y;
        }
    }

    private void FrameThumb_DragDelta(object? sender, VectorEventArgs e) =>
        Element_DragDelta(e.Vector, CardElement.Frame);

    private void TitleBoxThumb_DragDelta(object? sender, VectorEventArgs e) =>
        Element_DragDelta(e.Vector, CardElement.TitleBox);

    private void ArtThumb_DragDelta(object? sender, VectorEventArgs e) =>
        Element_DragDelta(e.Vector, CardElement.Art);

    private void FactionThumb_DragDelta(object? sender, VectorEventArgs e) =>
        Element_DragDelta(e.Vector, CardElement.Faction);

    private void MaxWorkersThumb_DragDelta(object? sender, VectorEventArgs e) =>
        Element_DragDelta(e.Vector, CardElement.MaxWorkersIcon);

    private void NameThumb_DragDelta(object? sender, VectorEventArgs e) =>
        Element_DragDelta(e.Vector, CardElement.Name);

    private void IdThumb_DragDelta(object? sender, VectorEventArgs e) =>
        Element_DragDelta(e.Vector, CardElement.Id);

    private void FooterThumb_DragDelta(object? sender, VectorEventArgs e) =>
        Element_DragDelta(e.Vector, CardElement.Footer);

    private void InitiativeCostThumb_DragDelta(object? sender, VectorEventArgs e) =>
        Element_DragDelta(e.Vector, CardElement.InitiativeCostIcon);

    private void InitiativeCostThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.InitiativeCostIcon);

    private void ProductionThumb_DragDelta(object? sender, VectorEventArgs e) =>
        Element_DragDelta(e.Vector, CardElement.ProductionIcon);

    private void ProductionThumb_Tapped(object? sender, TappedEventArgs e) =>
        Element_Tapped(sender, e, CardElement.ProductionIcon);
}