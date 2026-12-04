using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using OpenCardGame.Core;

namespace OpenCardGame.CardMaker;

public class TitleBoxToImageConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string titleBoxName && !string.IsNullOrWhiteSpace(titleBoxName) && titleBoxName != "None")
        {
            try
            {
                string relativePath = $"Assets/TitleBoxes/{titleBoxName}";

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