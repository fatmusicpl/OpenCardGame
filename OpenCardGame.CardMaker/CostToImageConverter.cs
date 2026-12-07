using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using OpenCardGame.Core;

namespace OpenCardGame.CardMaker;

public class CostToImageConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Oczekujemy liczby (int) – wartości 1..23
        if (value is int cost && cost >= 1 && cost <= 23)
        {
            try
            {
                string relativePath = $"Assets/Icons/Costs/initiative{cost}.png";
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