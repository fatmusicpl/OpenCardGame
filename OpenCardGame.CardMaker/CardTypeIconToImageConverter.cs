using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using OpenCardGame.Core;

namespace OpenCardGame.CardMaker;

public class CardTypeIconToImageConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var fileName = value as string;
        if (string.IsNullOrWhiteSpace(fileName) || fileName == "None") return null;

        try
        {
            var stream = AssetHelper.GetAssetStream($"Assets/Icons/CardTypes/{fileName}");
            if (stream != null)
            {
                var bmp = new Bitmap(stream);
                stream.Dispose(); // zamykamy dopiero po utworzeniu bitmapy
                return bmp;
            }
        }
        catch { return null; }
        return null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}