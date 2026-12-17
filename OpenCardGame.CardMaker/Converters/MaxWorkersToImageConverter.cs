namespace OpenCardGame.CardMaker.Converters;

public class MaxWorkersToImageConverter : AssetBitmapConverter
{
    protected override string? GetAssetPath(object? value)
    {
        if (value is int maxWorkers && maxWorkers >= 2 && maxWorkers <= 6)
            return $"Assets/Icons/Attributes/MaxWorkers{maxWorkers}.png";
        return null;
    }
}