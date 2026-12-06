using System;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using OpenCardGame.Core;
using OpenCardGame.Core.Models;

namespace OpenCardGame.CardMaker.Views;

public partial class PrintCardView : UserControl
{
    private Card? _currentCard;

    public PrintCardView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        // Odpinamy stare zdarzenia, jeśli karta się zmieniła
        if (_currentCard != null)
        {
            _currentCard.BackgroundLayers.CollectionChanged -= BackgroundLayers_CollectionChanged;
        }

        _currentCard = DataContext as Card;

        // Podpinamy nowe zdarzenia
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
        // 1. Usuwamy stare obrazki tła z Canvasu
        var toRemove = PrintCanvas.Children.OfType<Image>().Where(img => img.Tag?.ToString() == "bg-layer").ToList();
        foreach (var img in toRemove)
        {
            PrintCanvas.Children.Remove(img);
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

            // Bindowanie źródła obrazka (korzysta z konwertera zdefiniowanego w App.axaml)
            img.Bind(Image.SourceProperty, new Binding(nameof(BackgroundLayer.ImagePath))
            {
                Converter = Application.Current!.FindResource("BackgroundNameToBitmapConverter") as IValueConverter
            });

            // Bindowanie pozycji, rozmiaru i ZIndex
            img.Bind(Canvas.LeftProperty, new Binding(nameof(BackgroundLayer.X)));
            img.Bind(Canvas.TopProperty, new Binding(nameof(BackgroundLayer.Y)));
            img.Bind(WidthProperty, new Binding(nameof(BackgroundLayer.Width)));
            img.Bind(HeightProperty, new Binding(nameof(BackgroundLayer.Height)));
            img.Bind(Panel.ZIndexProperty, new Binding(nameof(BackgroundLayer.ZIndex)));

            PrintCanvas.Children.Add(img);
        }
    }
}