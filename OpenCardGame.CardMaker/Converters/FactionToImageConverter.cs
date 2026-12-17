using OpenCardGame.Core;

namespace OpenCardGame.CardMaker.Converters;

public class FactionToImageConverter : AssetBitmapConverter
{
    protected override string? GetAssetPath(object? value)
    {
        if (value is Faction faction)
        {
            string upper = faction.ToString().ToUpperInvariant();
            return $"Assets/Factions/{upper}.png";
        }
        return null;
    }
}