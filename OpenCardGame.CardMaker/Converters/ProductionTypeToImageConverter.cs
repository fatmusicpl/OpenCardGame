using OpenCardGame.Core;

namespace OpenCardGame.CardMaker.Converters;

public class ProductionTypeToImageConverter : AssetBitmapConverter
{
    protected override string? GetAssetPath(object? value)
    {
        if (value is ProductionType productionType)
        {
            string? fileName = productionType switch
            {
                ProductionType.Food5 => "food5.png",
                ProductionType.Food4Initiative2 => "food4initiative2.png",
                ProductionType.Food3Oil1Ore1 => "food3oil1ore1.png",
                _ => null
            };
            if (fileName != null) return $"Assets/Production/{fileName}";
        }
        return null;
    }
}