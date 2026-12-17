using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using OpenCardGame.Core;

namespace OpenCardGame.CardMaker.Converters;

public class BackgroundOptionToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is BackgroundOption option)
        {
            return option switch
            {
                BackgroundOption.White => Brushes.White,
                BackgroundOption.Black => Brushes.Black,
                BackgroundOption.Grey => Brushes.Gray,
                BackgroundOption.Transparent => Brushes.Transparent,
                _ => Brushes.Transparent
            };
        }
        return Brushes.Transparent;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}