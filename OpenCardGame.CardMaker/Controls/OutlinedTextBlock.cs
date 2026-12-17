using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace OpenCardGame.CardMaker.Controls;

public class OutlinedTextBlock : Control
{
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<OutlinedTextBlock, string?>(nameof(Text));

    public static readonly StyledProperty<IBrush?> FillProperty =
        AvaloniaProperty.Register<OutlinedTextBlock, IBrush?>(nameof(Fill), Brushes.White);

    public static readonly StyledProperty<IBrush?> StrokeProperty =
        AvaloniaProperty.Register<OutlinedTextBlock, IBrush?>(nameof(Stroke), Brushes.Black);

    public static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<OutlinedTextBlock, double>(nameof(StrokeThickness), 3.0);

    public static readonly StyledProperty<double> FontSizeProperty =
        AvaloniaProperty.Register<OutlinedTextBlock, double>(nameof(FontSize), 14.0);

    public static readonly StyledProperty<FontFamily> FontFamilyProperty =
        AvaloniaProperty.Register<OutlinedTextBlock, FontFamily>(nameof(FontFamily), FontFamily.Default);

    public static readonly StyledProperty<FontWeight> FontWeightProperty =
        AvaloniaProperty.Register<OutlinedTextBlock, FontWeight>(nameof(FontWeight), FontWeight.Normal);

    public static readonly StyledProperty<FontStyle> FontStyleProperty =
        AvaloniaProperty.Register<OutlinedTextBlock, FontStyle>(nameof(FontStyle), FontStyle.Normal);

    public static readonly StyledProperty<TextAlignment> TextAlignmentProperty =
        AvaloniaProperty.Register<OutlinedTextBlock, TextAlignment>(nameof(TextAlignment), TextAlignment.Center);

    public string? Text { get => GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public IBrush? Fill { get => GetValue(FillProperty); set => SetValue(FillProperty, value); }
    public IBrush? Stroke { get => GetValue(StrokeProperty); set => SetValue(StrokeProperty, value); }
    public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }
    public double FontSize { get => GetValue(FontSizeProperty); set => SetValue(FontSizeProperty, value); }
    public FontFamily FontFamily { get => GetValue(FontFamilyProperty); set => SetValue(FontFamilyProperty, value); }
    public FontWeight FontWeight { get => GetValue(FontWeightProperty); set => SetValue(FontWeightProperty, value); }
    public FontStyle FontStyle { get => GetValue(FontStyleProperty); set => SetValue(FontStyleProperty, value); }
    public TextAlignment TextAlignment { get => GetValue(TextAlignmentProperty); set => SetValue(TextAlignmentProperty, value); }

    static OutlinedTextBlock()
    {
        AffectsRender<OutlinedTextBlock>(
            TextProperty, FillProperty, StrokeProperty, StrokeThicknessProperty,
            FontSizeProperty, FontFamilyProperty, FontWeightProperty, FontStyleProperty, TextAlignmentProperty);
        AffectsMeasure<OutlinedTextBlock>(
            TextProperty, FontSizeProperty, FontFamilyProperty, FontWeightProperty, FontStyleProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var ft = CreateFormattedText();
        return new Size(ft.Width + StrokeThickness * 2, ft.Height + StrokeThickness * 2);
    }

    public override void Render(DrawingContext context)
    {
        var ft = CreateFormattedText();

        // Rysujemy obrys: kilka kopii przesuniętych wokół (efekt grubego stroke)
        if (Stroke != null && StrokeThickness > 0)
        {
            var geo = ft.BuildGeometry(new Point(StrokeThickness, StrokeThickness));
            if (geo != null)
            {
                var pen = new Pen(Stroke, StrokeThickness * 2, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
                context.DrawGeometry(null, pen, geo);
            }
        }

        // Wypełnienie
        if (Fill != null)
        {
            context.DrawText(ft, new Point(StrokeThickness, StrokeThickness));
        }
    }

    private FormattedText CreateFormattedText()
    {
        var typeface = new Typeface(FontFamily, FontStyle, FontWeight);
        return new FormattedText(
            Text ?? string.Empty,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            typeface,
            FontSize,
            Fill ?? Brushes.White);
    }
}