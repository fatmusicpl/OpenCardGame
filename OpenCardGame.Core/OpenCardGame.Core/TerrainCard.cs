using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OpenCardGame.Core;

public class TerrainCard : Card
{
    public override CardType CardType => CardType.Terrain;
    private TerrainType _terrainType;
    public TerrainType TerrainType
    {
        get => _terrainType;
        set { if (_terrainType != value) { _terrainType = value; OnPropertyChanged(); } }
    }

    private int _maxWorkers;
    public int MaxWorkers
    {
        get => _maxWorkers;
        set { if (_maxWorkers != value) { _maxWorkers = value; OnPropertyChanged(); } }
    }

    public List<ResourceYield> Yields { get; set; } = new();
}