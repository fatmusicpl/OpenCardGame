using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using OpenCardGame.Core;

namespace OpenCardGame.CardMaker;

public class FrameToImageConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string frameName && !string.IsNullOrEmpty(frameName) && frameName != "None")
        {
            try
            {
                // Zakładamy, że pliki są w Assets/Frames/Nazwa.png
                string relativePath = $"Assets/CardBorders/{frameName}";

                using var stream = AssetHelper.GetAssetStream(relativePath);
                if (stream != null)
                {
                    return new Bitmap(stream);
                }
            }
            catch
            {
                return null;
            }
        }
        return null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}