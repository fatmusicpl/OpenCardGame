using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using OpenCardGame.Core.Models;

namespace OpenCardGame.Core;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(TerrainCard), "terrain")]
[JsonDerivedType(typeof(CityCard), "city")]
[JsonDerivedType(typeof(BuildingCard), "building")]
[JsonDerivedType(typeof(WeaponCard), "weapon")]
[JsonDerivedType(typeof(WarriorCard), "warrior")]
[JsonDerivedType(typeof(WorkerCard), "worker")]


public abstract class Card : INotifyPropertyChanged
{
    private string? _artworkPath;
    public string? ArtworkPath
    {
        get => _artworkPath;
        set
        {
            if (_artworkPath != value)
            {
                _artworkPath = value;
                OnPropertyChanged(); // To jest kluczowe, aby UI wiedziało o zmianie!
            }
        }
    }
    // --- WŁAŚCIWOŚCI IKONY PODTYPU (CARD TYPE ICON) ---
    private string _cardTypeIconName = "None";
    public string CardTypeIconName
    {
        get => _cardTypeIconName;
        set
        {
            var newValue = value ?? "None";
            if (_cardTypeIconName != newValue)
            {
                _cardTypeIconName = newValue;
                OnPropertyChanged();
            }
        }
    }

    private bool _isAuthorBold = false;
    public bool IsAuthorBold { get => _isAuthorBold; set { if (_isAuthorBold != value) { _isAuthorBold = value; OnPropertyChanged(); } } }

    private bool _isAuthorItalic = false;
    public bool IsAuthorItalic { get => _isAuthorItalic; set { if (_isAuthorItalic != value) { _isAuthorItalic = value; OnPropertyChanged(); } } }

    private const double CardTypeAspectRatio = 5.0 / 6.0;
    private bool _isUpdatingCardTypeSize = false;

    private double _cardTypeX = 10;
    public double CardTypeX { get => _cardTypeX; set { if (_cardTypeX != value) { _cardTypeX = value; OnPropertyChanged(); } } }

    private double _cardTypeY = 10; 
    public double CardTypeY { get => _cardTypeY; set { if (_cardTypeY != value) { _cardTypeY = value; OnPropertyChanged(); } } }

    private double _cardTypeWidth = 60;
    public double CardTypeWidth
    {
        get => _cardTypeWidth;
        set
        {
            if (_isUpdatingCardTypeSize) return;
            if (System.Math.Abs(_cardTypeWidth - value) > 0.01)
            {
                _isUpdatingCardTypeSize = true;
                _cardTypeWidth = value;
                _cardTypeHeight = value / CardTypeAspectRatio;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CardTypeHeight));
                _isUpdatingCardTypeSize = false;
            }
        }
    }

    private double _cardTypeHeight = 60;
    public double CardTypeHeight
    {
        get => _cardTypeHeight;
        set
        {
            if (_isUpdatingCardTypeSize) return;
            if (System.Math.Abs(_cardTypeHeight - value) > 0.01)
            {
                _isUpdatingCardTypeSize = true;
                _cardTypeHeight = value;
                _cardTypeWidth = value * CardTypeAspectRatio;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CardTypeWidth));
                _isUpdatingCardTypeSize = false;
            }
        }
    }

    private int _cardTypeZIndex = 8;
    public int CardTypeZIndex { get => _cardTypeZIndex; set { if (_cardTypeZIndex != value) { _cardTypeZIndex = value; OnPropertyChanged(); } } }

    private bool _cardTypeIsVisible = true;
    public bool CardTypeIsVisible { get => _cardTypeIsVisible; set { if (_cardTypeIsVisible != value) { _cardTypeIsVisible = value; OnPropertyChanged(); } } }

    private double _cardTypeOpacity = 1.0;
    public double CardTypeOpacity { get => _cardTypeOpacity; set { if (_cardTypeOpacity != value) { _cardTypeOpacity = value; OnPropertyChanged(); } } }
    // --- WŁAŚCIWOŚCI WIDOCZNOŚCI I PRZEZROCZYSTOŚCI DLA WSZYSTKICH ELEMENTÓW ---

    // Ramka
    private bool _frameIsVisible = true;
    public bool FrameIsVisible { get => _frameIsVisible; set { if (_frameIsVisible != value) { _frameIsVisible = value; OnPropertyChanged(); } } }
    private double _frameOpacity = 1.0;
    public double FrameOpacity { get => _frameOpacity; set { if (_frameOpacity != value) { _frameOpacity = value; OnPropertyChanged(); } } }

    // Tło nazwy (Title Box)
    private bool _titleBoxIsVisible = true;
    public bool TitleBoxIsVisible { get => _titleBoxIsVisible; set { if (_titleBoxIsVisible != value) { _titleBoxIsVisible = value; OnPropertyChanged(); } } }
    private double _titleBoxOpacity = 1.0;
    public double TitleBoxOpacity { get => _titleBoxOpacity; set { if (_titleBoxOpacity != value) { _titleBoxOpacity = value; OnPropertyChanged(); } } }

    // Nazwa
    private bool _nameIsVisible = true;
    public bool NameIsVisible { get => _nameIsVisible; set { if (_nameIsVisible != value) { _nameIsVisible = value; OnPropertyChanged(); } } }
    private double _nameOpacity = 1.0;
    public double NameOpacity { get => _nameOpacity; set { if (_nameOpacity != value) { _nameOpacity = value; OnPropertyChanged(); } } }

    // ID
    private bool _idIsVisible = true;
    public bool IdIsVisible { get => _idIsVisible; set { if (_idIsVisible != value) { _idIsVisible = value; OnPropertyChanged(); } } }
    private double _idOpacity = 1.0;
    public double IdOpacity { get => _idOpacity; set { if (_idOpacity != value) { _idOpacity = value; OnPropertyChanged(); } } }

    // Grafika (Art)
    private bool _artIsVisible = true;
    public bool ArtIsVisible { get => _artIsVisible; set { if (_artIsVisible != value) { _artIsVisible = value; OnPropertyChanged(); } } }
    private double _artOpacity = 1.0;
    public double ArtOpacity { get => _artOpacity; set { if (_artOpacity != value) { _artOpacity = value; OnPropertyChanged(); } } }

    // Stopka
    private bool _footerIsVisible = true;
    public bool FooterIsVisible { get => _footerIsVisible; set { if (_footerIsVisible != value) { _footerIsVisible = value; OnPropertyChanged(); } } }
    private double _footerOpacity = 1.0;
    public double FooterOpacity { get => _footerOpacity; set { if (_footerOpacity != value) { _footerOpacity = value; OnPropertyChanged(); } } }

    // Frakcja
    private bool _factionIsVisible = true;
    public bool FactionIsVisible { get => _factionIsVisible; set { if (_factionIsVisible != value) { _factionIsVisible = value; OnPropertyChanged(); } } }
    private double _factionOpacity = 1.0;
    public double FactionOpacity { get => _factionOpacity; set { if (_factionOpacity != value) { _factionOpacity = value; OnPropertyChanged(); } } }

    // Robotnicy (MaxWorkers)
    private bool _maxWorkersIsVisible = true;
    public bool MaxWorkersIsVisible { get => _maxWorkersIsVisible; set { if (_maxWorkersIsVisible != value) { _maxWorkersIsVisible = value; OnPropertyChanged(); } } }
    private double _maxWorkersOpacity = 1.0;
    public double MaxWorkersOpacity { get => _maxWorkersOpacity; set { if (_maxWorkersOpacity != value) { _maxWorkersOpacity = value; OnPropertyChanged(); } } }

    // Koszt (Initiative)
    private bool _costIsVisible = true;
    public bool CostIsVisible { get => _costIsVisible; set { if (_costIsVisible != value) { _costIsVisible = value; OnPropertyChanged(); } } }
    private double _costOpacity = 1.0;
    public double CostOpacity { get => _costOpacity; set { if (_costOpacity != value) { _costOpacity = value; OnPropertyChanged(); } } }

    // Produkcja
    private bool _productionIsVisible = true;
    public bool ProductionIsVisible { get => _productionIsVisible; set { if (_productionIsVisible != value) { _productionIsVisible = value; OnPropertyChanged(); } } }
    private double _productionOpacity = 1.0;
    public double ProductionOpacity { get => _productionOpacity; set { if (_productionOpacity != value) { _productionOpacity = value; OnPropertyChanged(); } } }


    // --- WŁAŚCIWOŚCI PRODUKCJI (ZASOBÓW) ---
    private ProductionType _productionType = ProductionType.None;
    public ProductionType ProductionType
    {
        get => _productionType;
        set { if (_productionType != value) { _productionType = value; OnPropertyChanged(); } }
    }


    private double _productionX = 150;
    public double ProductionX { get => _productionX; set { if (_productionX != value) { _productionX = value; OnPropertyChanged(); } } }

    private double _productionY = 350;
    public double ProductionY { get => _productionY; set { if (_productionY != value) { _productionY = value; OnPropertyChanged(); } } }

    private double _productionWidth = 60;
    public double ProductionWidth
    {
        get => _productionWidth;
        set { if (_productionWidth != value) { _productionWidth = value; OnPropertyChanged(); } }
    }

    private double _productionHeight = 60;
    public double ProductionHeight
    {
        get => _productionHeight;
        set { if (_productionHeight != value) { _productionHeight = value; OnPropertyChanged(); } }
    }

    private int _productionZIndex = 7;
    public int ProductionZIndex { get => _productionZIndex; set { if (_productionZIndex != value) { _productionZIndex = value; OnPropertyChanged(); } } }
    // --- WŁAŚCIWOŚCI TŁA NAZWY (TITLE BOX) ---
    private string _titleBoxName = "None";
    public string TitleBoxName { get => _titleBoxName; set { if (_titleBoxName != value) { _titleBoxName = value; OnPropertyChanged(); } } }

    private double _titleBoxX = 40;
    public double TitleBoxX { get => _titleBoxX; set { if (_titleBoxX != value) { _titleBoxX = value; OnPropertyChanged(); } } }

    private double _titleBoxY = 10;
    public double TitleBoxY { get => _titleBoxY; set { if (_titleBoxY != value) { _titleBoxY = value; OnPropertyChanged(); } } }

    private double _titleBoxWidth = 220;
    public double TitleBoxWidth { get => _titleBoxWidth; set { if (_titleBoxWidth != value) { _titleBoxWidth = value; OnPropertyChanged(); } } }

    private double _titleBoxHeight = 40;
    public double TitleBoxHeight { get => _titleBoxHeight; set { if (_titleBoxHeight != value) { _titleBoxHeight = value; OnPropertyChanged(); } } }

    private int _titleBoxZIndex = 5;
    public int TitleBoxZIndex { get => _titleBoxZIndex; set { if (_titleBoxZIndex != value) { _titleBoxZIndex = value; OnPropertyChanged(); } } }
    private string _nameFont = "Arial";
    public string NameFont { get => _nameFont; set { if (_nameFont != value) { _nameFont = value; OnPropertyChanged(); } } }
    private string _idFont = "Arial";
    public string IdFont { get => _idFont; set { if (_idFont != value) { _idFont = value; OnPropertyChanged(); } } }

    // --- WŁAŚCIWOŚCI CZCIONEK: NAZWA ---
    private double _nameFontSize = 18;
    public double NameFontSize { get => _nameFontSize; set { if (_nameFontSize != value) { _nameFontSize = value; OnPropertyChanged(); } } }

    private bool _isNameBold = false;
    public bool IsNameBold { get => _isNameBold; set { if (_isNameBold != value) { _isNameBold = value; OnPropertyChanged(); } } }

    private bool _isNameItalic = false;
    public bool IsNameItalic { get => _isNameItalic; set { if (_isNameItalic != value) { _isNameItalic = value; OnPropertyChanged(); } } }

    // --- WŁAŚCIWOŚCI CZCIONEK: ID ---
    private double _idFontSize = 10;
    public double IdFontSize { get => _idFontSize; set { if (_idFontSize != value) { _idFontSize = value; OnPropertyChanged(); } } }

    private bool _isIdBold = false;
    public bool IsIdBold { get => _isIdBold; set { if (_isIdBold != value) { _isIdBold = value; OnPropertyChanged(); } } }

    private bool _isIdItalic = false;
    public bool IsIdItalic { get => _isIdItalic; set { if (_isIdItalic != value) { _isIdItalic = value; OnPropertyChanged(); } } }

    // --- WŁAŚCIWOŚCI RAMKI KARTY ---
    private string _frameName = "None"; // Domyślnie brak ramki
    public string FrameName { get => _frameName; set { if (_frameName != value) { _frameName = value; OnPropertyChanged(); } } }

    private double _frameX = 0;
    public double FrameX { get => _frameX; set { if (_frameX != value) { _frameX = value; OnPropertyChanged(); } } }

    private double _frameY = 0;
    public double FrameY { get => _frameY; set { if (_frameY != value) { _frameY = value; OnPropertyChanged(); } } }

    private double _frameWidth = 300;
    public double FrameWidth { get => _frameWidth; set { if (_frameWidth != value) { _frameWidth = value; OnPropertyChanged(); } } }

    private double _frameHeight = 420;
    public double FrameHeight { get => _frameHeight; set { if (_frameHeight != value) { _frameHeight = value; OnPropertyChanged(); } } }

    private int _frameZIndex = 0; // Najniższy Z-Index
    public int FrameZIndex { get => _frameZIndex; set { if (_frameZIndex != value) { _frameZIndex = value; OnPropertyChanged(); } } }

    [JsonIgnore] // Ignorujemy w JSON, bo typ wynika z klasy
    public abstract CardType CardType { get; }
    private string _id = string.Empty;

    // --- WŁAŚCIWOŚCI KOLORU TEKSTU ---
    private string _nameColor = "#FFFFFF"; // Domyślnie biały
    public string NameColor { get => _nameColor; set { if (_nameColor != value) { _nameColor = value; OnPropertyChanged(); } } }

    private string _idColor = "#D3D3D3"; // Domyślnie jasnoszary
    public string IdColor { get => _idColor; set { if (_idColor != value) { _idColor = value; OnPropertyChanged(); } } }

    // Upewnij się, że masz using System.Collections.ObjectModel;
    public ObservableCollection<BackgroundLayer> BackgroundLayers { get; set; } = new();

    public string Id
    {
        get => _id;
        set { if (_id != value) { _id = value; OnPropertyChanged(); } }
    }

    private string _author = string.Empty;
    public string Author
    {
        get => _author;
        set { if (_author != value) { _author = value; OnPropertyChanged(); } }
    }

    // --- WŁAŚCIWOŚCI AUTORA KARTY ---
    private double _authorX = 40;
    public double AuthorX { get => _authorX; set { if (_authorX != value) { _authorX = value; OnPropertyChanged(); } } }

    private double _authorY = 55;
    public double AuthorY { get => _authorY; set { if (_authorY != value) { _authorY = value; OnPropertyChanged(); } } }

    private int _authorZIndex = 10;
    public int AuthorZIndex { get => _authorZIndex; set { if (_authorZIndex != value) { _authorZIndex = value; OnPropertyChanged(); } } }

    private string _authorColor = "#D3D3D3";
    public string AuthorColor { get => _authorColor; set { if (_authorColor != value) { _authorColor = value; OnPropertyChanged(); } } }

    private double _authorFontSize = 10;
    public double AuthorFontSize { get => _authorFontSize; set { if (_authorFontSize != value) { _authorFontSize = value; OnPropertyChanged(); } } }

    private bool _authorIsVisible = true;
    public bool AuthorIsVisible { get => _authorIsVisible; set { if (_authorIsVisible != value) { _authorIsVisible = value; OnPropertyChanged(); } } }

    private double _authorOpacity = 1.0;
    public double AuthorOpacity { get => _authorOpacity; set { if (_authorOpacity != value) { _authorOpacity = value; OnPropertyChanged(); } } }

    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set { if (_name != value) { _name = value; OnPropertyChanged(); } }
    }

    private Faction _faction;
    public Faction Faction
    {
        get => _faction;
        set { if (_faction != value) { _faction = value; OnPropertyChanged(); } }
    }

    private BackgroundOption _backgroundOption = BackgroundOption.Transparent;
    public BackgroundOption BackgroundOption
    {
        get => _backgroundOption;
        set { if (_backgroundOption != value) { _backgroundOption = value; OnPropertyChanged(); } }
    }

    public string[] Authors { get; set; } = [];
    public Cost Cost { get; set; } = new();
    public Consumption Consumption { get; set; } = new();
    public List<Bonus> Bonuses { get; set; } = [];

    // --- WŁAŚCIWOŚCI NAZWY KARTY ---
    private double _nameX = 40;
    public double NameX { get => _nameX; set { if (_nameX != value) { _nameX = value; OnPropertyChanged(); } } }

    private double _nameY = 10;
    public double NameY { get => _nameY; set { if (_nameY != value) { _nameY = value; OnPropertyChanged(); } } }

    private int _nameZIndex = 10;
    public int NameZIndex { get => _nameZIndex; set { if (_nameZIndex != value) { _nameZIndex = value; OnPropertyChanged(); } } }

    // --- WŁAŚCIWOŚCI ID KARTY ---
    private double _idX = 40;
    public double IdX { get => _idX; set { if (_idX != value) { _idX = value; OnPropertyChanged(); } } }

    private double _idY = 35;
    public double IdY { get => _idY; set { if (_idY != value) { _idY = value; OnPropertyChanged(); } } }

    private int _idZIndex = 10;
    public int IdZIndex { get => _idZIndex; set { if (_idZIndex != value) { _idZIndex = value; OnPropertyChanged(); } } }

    // --- WŁAŚCIWOŚCI IKONY KOSZTU (INITIATIVE) ---
    private const double CostAspectRatio = 259.0 / 333.0; // dopasuj, jeśli proporcje są inne
    private bool _isUpdatingCostSize = false;

    private double _costX = 10;
    public double CostX
    {
        get => _costX;
        set { if (_costX != value) { _costX = value; OnPropertyChanged(); } }
    }

    private double _costY = 300;
    public double CostY
    {
        get => _costY;
        set { if (_costY != value) { _costY = value; OnPropertyChanged(); } }
    }

    private double _costWidth = 50;
    public double CostWidth
    {
        get => _costWidth;
        set
        {
            if (_isUpdatingCostSize) return;
            if (System.Math.Abs(_costWidth - value) > 0.01)
            {
                _isUpdatingCostSize = true;
                _costWidth = value;
                _costHeight = value / CostAspectRatio;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CostHeight));
                _isUpdatingCostSize = false;
            }
        }
    }

    private double _costHeight = 52;
    public double CostHeight
    {
        get => _costHeight;
        set
        {
            if (_isUpdatingCostSize) return;
            if (System.Math.Abs(_costHeight - value) > 0.01)
            {
                _isUpdatingCostSize = true;
                _costHeight = value;
                _costWidth = value * CostAspectRatio;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CostWidth));
                _isUpdatingCostSize = false;
            }
        }
    }

    private int _costZIndex = 6;
    public int CostZIndex
    {
        get => _costZIndex;
        set { if (_costZIndex != value) { _costZIndex = value; OnPropertyChanged(); } }
    }

    // --- WŁAŚCIWOŚCI GRAFIKI (ART) ---
    private double _artX = 15;
    public double ArtX { get => _artX; set { if (_artX != value) { _artX = value; OnPropertyChanged(); } } }

    private double _artY = 70;
    public double ArtY { get => _artY; set { if (_artY != value) { _artY = value; OnPropertyChanged(); } } }

    private double _artWidth = 270;
    public double ArtWidth { get => _artWidth; set { if (_artWidth != value) { _artWidth = value; OnPropertyChanged(); } } }

    private double _artHeight = 180;
    public double ArtHeight { get => _artHeight; set { if (_artHeight != value) { _artHeight = value; OnPropertyChanged(); } } }

    private int _artZIndex = 1;
    public int ArtZIndex { get => _artZIndex; set { if (_artZIndex != value) { _artZIndex = value; OnPropertyChanged(); } } }

    // --- WŁAŚCIWOŚCI STOPKI ---
    private double _footerX = 50;
    public double FooterX { get => _footerX; set { if (_footerX != value) { _footerX = value; OnPropertyChanged(); } } }

    private double _footerY = 330;
    public double FooterY { get => _footerY; set { if (_footerY != value) { _footerY = value; OnPropertyChanged(); } } }

    private int _footerZIndex = 10;
    public int FooterZIndex { get => _footerZIndex; set { if (_footerZIndex != value) { _footerZIndex = value; OnPropertyChanged(); } } }

    // --- WŁAŚCIWOŚCI OBRAZKA FRAKCJI ---
    private const double FactionAspectRatio = 240.0 / 1024.0;
    private bool _isUpdatingFactionSize = false;

    private double _factionX = 10;
    public double FactionX { get => _factionX; set { if (_factionX != value) { _factionX = value; OnPropertyChanged(); } } }

    private double _factionY = 10;
    public double FactionY { get => _factionY; set { if (_factionY != value) { _factionY = value; OnPropertyChanged(); } } }

    private double _factionWidth = 60;
    public double FactionWidth
    {
        get => _factionWidth;
        set
        {
            if (_isUpdatingFactionSize) return;
            if (System.Math.Abs(_factionWidth - value) > 0.01)
            {
                _isUpdatingFactionSize = true;
                _factionWidth = value;
                _factionHeight = value / FactionAspectRatio;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FactionHeight));
                _isUpdatingFactionSize = false;
            }
        }
    }

    private double _factionHeight = 256;
    public double FactionHeight
    {
        get => _factionHeight;
        set
        {
            if (_isUpdatingFactionSize) return;
            if (System.Math.Abs(_factionHeight - value) > 0.01)
            {
                _isUpdatingFactionSize = true;
                _factionHeight = value;
                _factionWidth = value * FactionAspectRatio;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FactionWidth));
                _isUpdatingFactionSize = false;
            }
        }
    }

    private int _factionZIndex = 5;
    public int FactionZIndex { get => _factionZIndex; set { if (_factionZIndex != value) { _factionZIndex = value; OnPropertyChanged(); } } }

    // Mechanizm powiadamiania UI
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    // --- WŁAŚCIWOŚCI IKONY MAX ROBOTNIKÓW ---
    private const double MaxWorkersAspectRatio = 520.0 / 540.0;
    private bool _isUpdatingMaxWorkersSize = false;

    private double _maxWorkersX = 10;
    public double MaxWorkersX { get => _maxWorkersX; set { if (_maxWorkersX != value) { _maxWorkersX = value; OnPropertyChanged(); } } }

    private double _maxWorkersY = 360;
    public double MaxWorkersY { get => _maxWorkersY; set { if (_maxWorkersY != value) { _maxWorkersY = value; OnPropertyChanged(); } } }

    private double _maxWorkersWidth = 50;
    public double MaxWorkersWidth
    {
        get => _maxWorkersWidth;
        set
        {
            if (_isUpdatingMaxWorkersSize) return;
            if (System.Math.Abs(_maxWorkersWidth - value) > 0.01)
            {
                _isUpdatingMaxWorkersSize = true;
                _maxWorkersWidth = value;
                _maxWorkersHeight = value / MaxWorkersAspectRatio;
                OnPropertyChanged();
                OnPropertyChanged(nameof(MaxWorkersHeight));
                _isUpdatingMaxWorkersSize = false;
            }
        }
    }

    private double _maxWorkersHeight = 52;
    public double MaxWorkersHeight
    {
        get => _maxWorkersHeight;
        set
        {
            if (_isUpdatingMaxWorkersSize) return;
            if (System.Math.Abs(_maxWorkersHeight - value) > 0.01)
            {
                _isUpdatingMaxWorkersSize = true;
                _maxWorkersHeight = value;
                _maxWorkersWidth = value * MaxWorkersAspectRatio;
                OnPropertyChanged();
                OnPropertyChanged(nameof(MaxWorkersWidth));
                _isUpdatingMaxWorkersSize = false;
            }
        }
    }

    private int _maxWorkersZIndex = 6;
    public int MaxWorkersZIndex { get => _maxWorkersZIndex; set { if (_maxWorkersZIndex != value) { _maxWorkersZIndex = value; OnPropertyChanged(); } } }
}

// --- Klasy pomocnicze, używane wewnątrz Card ---

public sealed class Cost : INotifyPropertyChanged
{
    private int _initiative;
    public int Initiative
    {
        get => _initiative;
        set { if (_initiative != value) { _initiative = value; OnPropertyChanged(); } }
    }

    private int? _production;
    public int? Production
    {
        get => _production;
        set { if (_production != value) { _production = value; OnPropertyChanged(); } }
    }

    private int? _steel;
    public int? Steel
    {
        get => _steel;
        set { if (_steel != value) { _steel = value; OnPropertyChanged(); } }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public sealed class Consumption : INotifyPropertyChanged
{
    private int? _fuel;
    public int? Fuel
    {
        get => _fuel;
        set { if (_fuel != value) { _fuel = value; OnPropertyChanged(); } }
    }

    private int? _production;
    public int? Production
    {
        get => _production;
        set { if (_production != value) { _production = value; OnPropertyChanged(); } }
    }

    private int? _steel;
    public int? Steel
    {
        get => _steel;
        set { if (_steel != value) { _steel = value; OnPropertyChanged(); } }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public sealed class Bonus
{
    public BonusType Type { get; set; }
    public int Value { get; set; }

    // Opcjonalne warunki, np. bonus tylko dla czołgów (Tank) lub frakcji Czerwonej (Red)
    public WeaponType? TargetWeaponType { get; set; }
    public Faction? TargetFaction { get; set; }
    public string? TargetClan { get; set; }
}

public sealed class ResourceYield
{
    public ResourceType Resource { get; set; }
    public int Amount { get; set; } = 1;
}

public sealed class Conversion
{
    public ResourceType Input { get; set; }
    public int InputAmount { get; set; } = 1;
    public ResourceType Output { get; set; }
    public int OutputPerWorker { get; set; } = 1;
}

public enum ProductionType
{
    None,
    Food5,
    Food4Initiative2,
    Food3Oil1Ore1
}