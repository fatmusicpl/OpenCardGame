namespace OpenCardGame.CardMaker.Converters;

public class CostToImageConverter : AssetBitmapConverter
{
    protected override string? GetAssetPath(object? value)
    {
        if (value is int cost && cost >= 1 && cost <= 23)
            return $"Assets/Icons/Costs/initiative{cost}.png";
        return null;
    }
}