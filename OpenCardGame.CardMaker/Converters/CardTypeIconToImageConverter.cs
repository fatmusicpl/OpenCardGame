namespace OpenCardGame.CardMaker.Converters;

public class CardTypeIconToImageConverter : AssetBitmapConverter
{
    protected override string? GetAssetPath(object? value)
    {
        var fileName = value as string;
        if (string.IsNullOrWhiteSpace(fileName) || fileName == "None") return null;
        return $"Assets/Icons/CardTypes/{fileName}";
    }
}