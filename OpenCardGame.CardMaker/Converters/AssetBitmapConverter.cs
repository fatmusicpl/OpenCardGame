using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using OpenCardGame.Core;

namespace OpenCardGame.CardMaker.Converters;

public abstract class AssetBitmapConverter : IValueConverter
{
    protected abstract string? GetAssetPath(object? value);

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var relativePath = GetAssetPath(value);
        if (string.IsNullOrWhiteSpace(relativePath)) return null;

        try
        {
            var stream = AssetHelper.GetAssetStream(relativePath);
            if (stream == null) return null;

            var bitmap = new Bitmap(stream);
            stream.Dispose();
            return bitmap;
        }
        catch
        {
            return null;
        }
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}