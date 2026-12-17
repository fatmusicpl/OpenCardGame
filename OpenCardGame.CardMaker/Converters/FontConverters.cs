using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace OpenCardGame.CardMaker.Converters;

// Konwerter zamieniający ścieżkę (string) na obiekt czcionki
public class StringToFontFamilyConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string fontString && !string.IsNullOrWhiteSpace(fontString))
        {
            try
            {
                return new FontFamily(fontString);
            }
            catch
            {
                return FontFamily.Default; // W razie błędu wróć do domyślnej
            }
        }
        return FontFamily.Default;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

// Konwerter do "ładnego" wyświetlania nazwy czcionki na liście (obcina avares://...)
public class FontNameConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string fontString && fontString.Contains('#'))
        {
            // Zwraca tylko część po znaku #, np. "Cinzel"
            return fontString.Split('#')[1];
        }
        return value;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

// Konwerter: bool -> FontWeight (Pogrubienie)
public class BoolToFontWeightConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return (value is bool isBold && isBold) ? FontWeight.Bold : FontWeight.Normal;
    }
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
}

// Konwerter: bool -> FontStyle (Kursywa)
public class BoolToFontStyleConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return (value is bool isItalic && isItalic) ? FontStyle.Italic : FontStyle.Normal;
    }
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
}