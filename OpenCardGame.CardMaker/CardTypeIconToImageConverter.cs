using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using OpenCardGame.Core;

namespace OpenCardGame.CardMaker;

public class CardTypeIconToImageConverter : IValueConverter
{
    // Słownik przechowujący wczytane obrazki, aby nie ładować ich za każdym razem od nowa
    private static readonly Dictionary<string, Bitmap> _cache = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var fileName = value as string;
        if (string.IsNullOrWhiteSpace(fileName) || fileName == "None") return null;

        // Jeśli obrazek jest już w pamięci, zwracamy go
        if (_cache.TryGetValue(fileName, out var cachedBitmap))
        {
            return cachedBitmap;
        }

        try
        {
            using var stream = AssetHelper.GetAssetStream($"Assets/Icons/CardTypes/{fileName}");
            if (stream != null)
            {
                var bitmap = new Bitmap(stream);
                _cache[fileName] = bitmap; // Zapisujemy w pamięci podręcznej
                return bitmap;
            }
        }
        catch
        {
            return null;
        }

        return null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}