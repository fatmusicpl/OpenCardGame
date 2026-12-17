using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using OpenCardGame.Core;

namespace OpenCardGame.CardMaker;

public class ProductionTypeToImageConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is ProductionType productionType)
        {
            string fileName = productionType switch
            {
                ProductionType.Food5 => "food5.png",
                ProductionType.Food4Initiative2 => "food4initiative2.png",
                ProductionType.Food3Oil1Ore1 => "food3oil1ore1.png",
                _ => string.Empty
            };

            if (!string.IsNullOrEmpty(fileName))
            {
                try
                {
                    using var stream = AssetHelper.GetAssetStream($"Assets/Production/{fileName}");
                    if (stream != null) return new Bitmap(stream);
                }
                catch { return null; }
            }
        }
        return null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}