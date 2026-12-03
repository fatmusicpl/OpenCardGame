using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using OpenCardGame.Core;

namespace OpenCardGame.CardMaker;

public class MaxWorkersToImageConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Oczekujemy liczby (int)
        if (value is int maxWorkers && maxWorkers >= 2 && maxWorkers <= 6)
        {
            try
            {
                string relativePath = $"Assets/Icons/Attributes/MaxWorkers{maxWorkers}.png";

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