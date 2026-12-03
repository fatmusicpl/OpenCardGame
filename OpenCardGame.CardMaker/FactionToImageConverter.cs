using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using OpenCardGame.Core;

namespace OpenCardGame.CardMaker;

public class FactionToImageConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Faction faction)
        {
            try
            {
                string upperFaction = faction.ToString().ToUpperInvariant();
                string relativePath = $"Assets/Factions/{upperFaction}.png";

                using var stream = AssetHelper.GetAssetStream(relativePath);
                if (stream != null)
                {
                    return new Bitmap(stream);
                }
            }
            catch
            {
                // Ignorujemy błędy podczas podglądu (design-time)
                return null;
            }
        }
        return null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}