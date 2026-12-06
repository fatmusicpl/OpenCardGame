using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using OpenCardGame.Core;

namespace OpenCardGame.CardMaker;

public class BackgroundNameToBitmapConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var imageName = value as string;
        if (string.IsNullOrWhiteSpace(imageName)) return null;

        using var stream = AssetHelper.GetAssetStream($"Assets/Backgrounds/{imageName}");

        if (stream == null) return null;

        return new Bitmap(stream); // W Avalonii: new Bitmap(stream)
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}