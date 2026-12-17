namespace OpenCardGame.CardMaker.Converters;

public class TitleBoxToImageConverter : AssetBitmapConverter
{
    protected override string? GetAssetPath(object? value)
    {
        if (value is string titleBoxName && !string.IsNullOrWhiteSpace(titleBoxName) && titleBoxName != "None")
            return $"Assets/TitleBoxes/{titleBoxName}";
        return null;
    }
}