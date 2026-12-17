namespace OpenCardGame.CardMaker.Converters;

public class BackgroundNameToBitmapConverter : AssetBitmapConverter
{
    protected override string? GetAssetPath(object? value)
    {
        var imageName = value as string;
        if (string.IsNullOrWhiteSpace(imageName)) return null;
        return $"Assets/Backgrounds/{imageName}";
    }
}