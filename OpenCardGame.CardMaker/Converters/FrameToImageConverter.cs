namespace OpenCardGame.CardMaker.Converters;

public class FrameToImageConverter : AssetBitmapConverter
{
    protected override string? GetAssetPath(object? value)
    {
        if (value is string frameName && !string.IsNullOrWhiteSpace(frameName) && frameName != "None")
            return $"Assets/CardBorders/{frameName}";
        return null;
    }
}