using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OpenCardGame.CardMaker.Services;
using OpenCardGame.CardMaker.Views;
using OpenCardGame.Core;
using OpenCardGame.Core.Models;

namespace OpenCardGame.CardMaker.ViewModels;

public enum CardElement { None, Name, Id, Art, Footer, Faction, MaxWorkersIcon, Frame, TitleBox, InitiativeCostIcon, ProductionIcon, CardTypeIcon, Author }

public record ColorOption(string Name, string Hex);


public partial class MainWindowViewModel : ViewModelBase
{
    private readonly CardStorageService _storageService = new();
    private readonly PdfExportService _pdfExportService = new();

    [ObservableProperty] private ObservableCollection<Card> _cards;
    [ObservableProperty] private Card? _selectedCard;

    // --- WŁAŚCIWOŚCI PANELI (POZYCJA I ROZMIAR) ---
    [ObservableProperty] private double _propsPanelX = 10;
    [ObservableProperty] private double _propsPanelY = 10;
    [ObservableProperty] private double _propsPanelWidth = 380;
    [ObservableProperty] private double _propsPanelHeight = 450;

    [ObservableProperty] private double _graphicPanelX = 10;
    [ObservableProperty] private double _graphicPanelY = 480;
    [ObservableProperty] private double _graphicPanelWidth = 380;
    [ObservableProperty] private double _graphicPanelHeight = 450;

    [ObservableProperty] private double _layersPanelX = 420; 
    [ObservableProperty] private double _layersPanelY = 10;
    [ObservableProperty] private double _layersPanelWidth = 380;
    [ObservableProperty] private double _layersPanelHeight = 450;

    // Stany zaznaczenia
    [ObservableProperty] private bool _isNameSelected;
    [ObservableProperty] private bool _isIdSelected;
    [ObservableProperty] private bool _isAuthorSelected;
    [ObservableProperty] private bool _isArtSelected;
    [ObservableProperty] private bool _isFooterSelected;
    [ObservableProperty] private bool _isFactionSelected;
    [ObservableProperty] private bool _isMaxWorkersIconSelected;
    [ObservableProperty] private bool _isFrameSelected;
    [ObservableProperty] private bool _isInitiativeCostIconSelected;
    [ObservableProperty] private bool _isCardTypeIconSelected;
    [ObservableProperty] private bool _isProductionIconSelected;

    public ObservableCollection<LayerItemViewModel> Layers { get; } = new();


    public ObservableCollection<string> SetCodes { get; } = new() { "Base2027", "Ext2027" };
    [ObservableProperty] private string? _selectedSetCode;
    [ObservableProperty] private string? _newSetCode;


    public IReadOnlyList<Faction> Factions { get; } = Enum.GetValues<Faction>();
    public IReadOnlyList<TerrainType> TerrainTypes { get; } = Enum.GetValues<TerrainType>();
    public IReadOnlyList<BackgroundOption> BackgroundOptions { get; } = Enum.GetValues<BackgroundOption>();
    public IReadOnlyList<CardType> CardTypes { get; } = Enum.GetValues<CardType>();
    [ObservableProperty] private string? _selectedBackgroundToAdd;

    public bool IsTerrainCardSelected => SelectedCard is TerrainCard;

    public void RebuildLayers()
    {
        Layers.Clear();
        if (SelectedCard == null) return;

        var card = SelectedCard;

        foreach (var bg in card.BackgroundLayers)
            Layers.Add(new LayerItemViewModel(card, $"Tło: {bg.ImagePath}", CardElement.None, bg));

        Layers.Add(new LayerItemViewModel(card, "Ramka", CardElement.Frame));
        Layers.Add(new LayerItemViewModel(card, "Tło nazwy", CardElement.TitleBox));
        Layers.Add(new LayerItemViewModel(card, "Nazwa", CardElement.Name));
        Layers.Add(new LayerItemViewModel(card, "ID Karty", CardElement.Id));
        Layers.Add(new LayerItemViewModel(card, "Autor", CardElement.Author));
        Layers.Add(new LayerItemViewModel(card, "Grafika / Art", CardElement.Art));
        Layers.Add(new LayerItemViewModel(card, "Stopka", CardElement.Footer));
        Layers.Add(new LayerItemViewModel(card, "Frakcja", CardElement.Faction));
        Layers.Add(new LayerItemViewModel(card, "Robotnicy", CardElement.MaxWorkersIcon));
        Layers.Add(new LayerItemViewModel(card, "Koszt Inicjatywy", CardElement.InitiativeCostIcon));
        Layers.Add(new LayerItemViewModel(card, "Produkcja", CardElement.ProductionIcon));
        Layers.Add(new LayerItemViewModel(card, "Ikona Podtypu", CardElement.CardTypeIcon)); 

        SortLayers();
    }

    public void SortLayers()
    {
        var sorted = Layers.OrderByDescending(l => l.ZIndex).ToList();
        Layers.Clear();
        foreach (var l in sorted) Layers.Add(l);
    }

    [RelayCommand]
    private void MoveLayerUp(LayerItemViewModel layer)
    {
        if (layer == null) return;
        var index = Layers.IndexOf(layer);
        if (index > 0)
        {
            var above = Layers[index - 1];
            // Zamieniamy Z-Index miejscami
            int temp = layer.ZIndex;
            layer.ZIndex = above.ZIndex;
            above.ZIndex = temp;
            SortLayers();
        }
    }

    [RelayCommand]
    private void MoveLayerDown(LayerItemViewModel layer)
    {
        if (layer == null) return;
        var index = Layers.IndexOf(layer);
        if (index < Layers.Count - 1)
        {
            var below = Layers[index + 1];
            int temp = layer.ZIndex;
            layer.ZIndex = below.ZIndex;
            below.ZIndex = temp;
            SortLayers();
        }
    }
    partial void OnSelectedCardChanged(Card? value)
    {
        // Powiadamiamy UI, że wartość IsTerrainCardSelected mogła się zmienić
        OnPropertyChanged(nameof(IsTerrainCardSelected));
        RebuildLayers();
        UpdateAvailableCardTypeIcons();
    }

    // Metoda pomocnicza do tworzenia kontrolki dla danej karty
    private Control CreateCardPreview(Card card)
    {
        // Tworzymy nowy widok podglądu i ustawiamy mu DataContext na tymczasowy ViewModel
        // Aby nie mieszać z aktualnym stanem, tworzymy "kopię" ViewModelu dla tej jednej karty.
        // W uproszczeniu, jeśli CardPreviewView wiąże się z MainWindowViewModel,
        // musimy tymczasowo podmienić SelectedCard.
        // Lepszym rozwiązaniem jest stworzenie lekkiego, dedykowanego widoku tylko do druku.

        var preview = new CardPreviewView();
        // Ustawiamy kontekst danych na obiekt, który ma właściwość SelectedCard wskazującą na naszą kartę.
        // W tym celu możemy użyć anonimowego obiektu lub stworzyć prosty wrapper.
        preview.DataContext = new { SelectedCard = card }; // To może wymagać dostosowania bindingu w XAML
        return preview;
    }

    public IReadOnlyList<string> AvailableColors { get; } = new List<string>
    {
        "#FFFFFF", // Biały
        "#000000", // Czarny
        "#FFD700", // Złoty
        "#C0C0C0", // Srebrny
        "#FF4C4C", // Czerwony
        "#4C9AFF", // Niebieski
        "#4CFF4C", // Zielony
        "#FFA500", // Pomarańczowy
        "#800080", // Purpurowy
        "#00FFFF", // Cyjan
        "#FF00FF", // Magenta
        "#8B4513", // Brązowy
        "#2E8B57", // Morski
        "#DC143C", // Karmazynowy
        "#FFC0CB", // Różowy
        "#FFDAB9", // Brzoskwinia
        "#E6E6FA", // Lawendowy
        "#F5F5DC", // Beżowy
        "#708090", // Łupkowy
        "#36454F"  // Antracyt
    };

    public ObservableCollection<string> AvailableCardTypeIcons { get; } = new();
    [ObservableProperty] private string? _selectedCardTypeIconToAdd;

    private static readonly Dictionary<string, string[]> _iconMapping = new()
    {
        { "Plains", new[] { "plain1.png", "plain2.png" } },
        { "Forest", new[] { "forest1.png", "forest2.png" } },
        { "Mountains", new[] { "mountains1.png", "mountains2.png" } },
        { "Swamp", new[] { "swamp1.png", "swamp2.png" } },
        { "Hills", new[] { "hills1.png", "hills2.png" } },
        { "Desert", new[] { "desert1.png", "desert2.png" } },
        { "Coast", new[] { "coast1.png", "coast2.png" } },

        { "Armor", new[] { "armor1.png" } },
        { "Artillery", new[] { "artillery1.png", "artillery2.png", "artillery3.png" } },
        { "Bomber", new[] { "bomber1.png", "bomber2.png", "bomber3.png" } },
        { "CAS", new[] { "cas1.png", "cas2.png" } },
        { "Fighter", new[] { "fighter1.png", "fighter2.png", "fighter3.png" } },
        //{ "Missile", new[] { "missile1.png" } },
        { "Pistol", new[] { "pistol1.png", "pistol2.png", "pistol3.png" } },
        { "Rifle", new[] { "rifle1.png", "rifle2.png", "rifle3.png" } },
        //{ "SAM", new[] { "sam1.png" } },
        { "Shield", new[] { "shield1.png", "shield2.png" } },
        { "Sword", new[] { "sword1.png", "sword2.png", "sword3.png" } },
        { "Tank", new[] { "tank1.png", "tank2.png", "tank3.png" } },
        { "Vehicle", new[] { "vehicle1.png", "vehicle2.png", "vehicle3.png" } },
        { "Worker", new[] { "worker1.png" } },
        //{ "Drone", new[] { "drone1.png" } },
        //{ "AA", new[] { "aa1.png" }  },
        
    };

    private void UpdateAvailableCardTypeIcons()
    {
        if (SelectedCard == null) return;

        string? subtype = null;

        if (SelectedCard is TerrainCard tc)
        {
            subtype = tc.TerrainType.ToString();
        }
        else if (SelectedCard is WorkerCard)
        {
            subtype = "Worker"; // Klucz w _iconMapping
        }
        // else if (SelectedCard is WarriorCard wc) { subtype = wc.WeaponType.ToString(); } // przyszłość

        if (subtype != null && _iconMapping.ContainsKey(subtype))
        {
            var targetIcons = _iconMapping[subtype];

            bool listChanged = AvailableCardTypeIcons.Count != targetIcons.Length;
            if (!listChanged)
            {
                for (int i = 0; i < targetIcons.Length; i++)
                {
                    if (AvailableCardTypeIcons[i] != targetIcons[i])
                    {
                        listChanged = true;
                        break;
                    }
                }
            }

            if (listChanged)
            {
                AvailableCardTypeIcons.Clear();
                foreach (var icon in targetIcons)
                    AvailableCardTypeIcons.Add(icon);
            }

            if (string.IsNullOrEmpty(SelectedCard.CardTypeIconName) || !targetIcons.Contains(SelectedCard.CardTypeIconName))
            {
                SelectedCard.CardTypeIconName = targetIcons.FirstOrDefault() ?? "None";
            }
        }
        else
        {
            AvailableCardTypeIcons.Clear();
            SelectedCard.CardTypeIconName = "None";
        }
    }

    // Lista ramek (podmień nazwy na swoje pliki z Core/Assets/Frames)
    public IReadOnlyList<string> AvailableFrames { get; } = new List<string>
    {
        "None", "Neutral1.png", "Neutral2.png", "Neutral3.png"
    };

    public IReadOnlyList<string> AvailableTitleBoxes { get; } = new List<string>
    {
        "None", "Neutral1.png",  // Wpisz nazwy swoich plików
    };

    public IReadOnlyList<string> AvailableBackgrounds { get; } = new List<string>
    {
        "None",
        "background1.png",
        "background2.png",
        "background3.png",
        "background4.png",
    };

    [ObservableProperty] private BackgroundLayer? _selectedBackgroundLayer;

    [RelayCommand]
    private void AddBackground()
    {
        if (!string.IsNullOrEmpty(SelectedBackgroundToAdd) && SelectedCard != null)
        {
            int newZIndex = SelectedCard.BackgroundLayers.Any()
                ? SelectedCard.BackgroundLayers.Max(l => l.ZIndex) + 1
                : 0;

            var newLayer = new BackgroundLayer(SelectedBackgroundToAdd) { ZIndex = newZIndex };
            SelectedCard.BackgroundLayers.Add(newLayer);

            // Automatycznie zaznacz nowo dodaną warstwę (jeśli masz taką właściwość)
            SelectedBackgroundLayer = newLayer;
            RebuildLayers();
        }
    }

    [RelayCommand]
    private void RemoveBackground(BackgroundLayer layer)
    {
        if (layer != null && SelectedCard != null)
        {
            SelectedCard.BackgroundLayers.Remove(layer);
            if (SelectedBackgroundLayer == layer) SelectedBackgroundLayer = null;
            RebuildLayers();
        }
    }
    [ObservableProperty] private bool _isTitleBoxSelected;

    public IReadOnlyList<string> AvailableFonts { get; } = new List<string>
    {
        "Arial",
        "avares://OpenCardGame.CardMaker/Assets/Fonts/Cinzel#Cinzel",
        "avares://OpenCardGame.CardMaker/Assets/Fonts/Cormorant_Garamond/static#Cormorant Garamond",
        "avares://OpenCardGame.CardMaker/Assets/Fonts/Grenze_Gotisch/static#Grenze Gotisch",
        "avares://OpenCardGame.CardMaker/Assets/Fonts/Marcellus#Marcellus",
        "avares://OpenCardGame.CardMaker/Assets/Fonts/MedievalSharp#MedievalSharp",
    };

    public record ProductionOption(ProductionType Type, string DisplayName);
    public List<ProductionOption> AvailableProductions { get; } = new()
    {
        new(ProductionType.Food5, "5 żywności"),
        new(ProductionType.Food4Initiative2, "4 żywności + 2 inicjatywy"),
        new(ProductionType.Food3Oil1Ore1, "3 żywności + 1 ropy + 1 rudy"),
    };

    public MainWindowViewModel()
    {
        var savedCards = _storageService.Load();
        Cards = new ObservableCollection<Card>(savedCards);

        // Napraw wszystkie karty przy starcie
        foreach (var card in Cards)
        {
            if (card is TerrainCard tc && string.IsNullOrEmpty(card.CardTypeIconName))
            {
                var subtype = tc.TerrainType.ToString();
                if (_iconMapping.ContainsKey(subtype))
                {
                    card.CardTypeIconName = _iconMapping[subtype].FirstOrDefault() ?? "None";
                }
                else
                {
                    card.CardTypeIconName = "None";
                }
            }
            else if (string.IsNullOrEmpty(card.CardTypeIconName))
            {
                card.CardTypeIconName = "None";
            }
        }

        SelectedSetCode = SetCodes.FirstOrDefault();
        if (Cards.Count > 0) SelectedCard = Cards[0];
        RebuildLayers();
    }

    [RelayCommand]
    public void SaveCards()
    {
        foreach (var card in Cards)
        {
            if (card is TerrainCard tc)
            {
                var subtype = tc.TerrainType.ToString();
                if (_iconMapping.ContainsKey(subtype))
                {
                    var targetIcons = _iconMapping[subtype];
                    if (string.IsNullOrEmpty(card.CardTypeIconName) || !targetIcons.Contains(card.CardTypeIconName))
                        card.CardTypeIconName = targetIcons.FirstOrDefault() ?? "None";
                }
                else
                    card.CardTypeIconName = "None";
            }
            else if (card is WorkerCard)
            {
                var targetIcons = _iconMapping["Worker"];
                if (string.IsNullOrEmpty(card.CardTypeIconName) || !targetIcons.Contains(card.CardTypeIconName))
                    card.CardTypeIconName = targetIcons.FirstOrDefault() ?? "None";
            }
            else if (string.IsNullOrEmpty(card.CardTypeIconName))
            {
                card.CardTypeIconName = "None";
            }
        }

        _storageService.Save(Cards);
    }


    // Komenda eksportu
    [RelayCommand]
    private async Task ExportToPdf()
    {
        if (Cards.Count == 0) return;

        // Dla uproszczenia zapisujemy na Pulpit
        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string filePath = Path.Combine(desktopPath, "OpenCardGame_Wydruk.pdf");

        await _pdfExportService.ExportCardsToPdfAsync(filePath, Cards);

        Console.WriteLine($"Wyeksportowano do: {filePath}");
    }

    [RelayCommand]
    private void DeleteCard(Card? card)
    {
        if (card == null) return;

        Cards.Remove(card);

        // Jeśli usunęliśmy aktualnie zaznaczoną kartę, zaznacz pierwszą z listy (lub null)
        if (SelectedCard == card)
        {
            SelectedCard = Cards.FirstOrDefault();
            ClearSelection();
        }
    }

    [RelayCommand]
    private void DuplicateCard(Card? card)
    {
        if (card == null) return;

        // Głębokie kopiowanie obiektu przy użyciu JSON (wykorzystuje nasze atrybuty JsonPolymorphic)
        var json = System.Text.Json.JsonSerializer.Serialize(card);
        var clonedCard = System.Text.Json.JsonSerializer.Deserialize<Card>(json);

        if (clonedCard != null)
        {
            // Wyciągamy prefix z ID oryginalnej karty (np. "Base2027.")
            string prefix = "";
            if (card.Id.Contains('.'))
                prefix = card.Id.Substring(0, card.Id.LastIndexOf('.') + 1);
            else if (!string.IsNullOrEmpty(SelectedSetCode))
                prefix = $"{SelectedSetCode}.";

            // Znajdujemy najwyższy numer dla tego prefiksu, aby uniknąć duplikatów ID
            int maxNumber = 0;
            foreach (var c in Cards)
            {
                if (c.Id.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    string numberPart = c.Id.Substring(prefix.Length);
                    if (int.TryParse(numberPart, out int num) && num > maxNumber)
                        maxNumber = num;
                }
            }

            clonedCard.Id = $"{prefix}{maxNumber + 1:0000}";
            clonedCard.Name = clonedCard.Name + " (Kopia)";

            Cards.Add(clonedCard);
            SelectedCard = clonedCard;
            ClearSelection();
        }
    }

    public bool IsElementSelected(CardElement element) => element switch
    {
        CardElement.Name => IsNameSelected,
        CardElement.Id => IsIdSelected,
        CardElement.Author => IsAuthorSelected,
        CardElement.Art => IsArtSelected,
        CardElement.Footer => IsFooterSelected,
        CardElement.Faction => IsFactionSelected,
        CardElement.MaxWorkersIcon => IsMaxWorkersIconSelected,
        CardElement.Frame => IsFrameSelected,
        CardElement.InitiativeCostIcon => IsInitiativeCostIconSelected,
        CardElement.ProductionIcon => IsProductionIconSelected,
        CardElement.CardTypeIcon => IsCardTypeIconSelected,

        _ => false
    };

    public void SelectElement(CardElement element, bool isShiftPressed)
    {
        if (!isShiftPressed)
        {
            IsNameSelected = false;
            IsIdSelected = false;
            IsArtSelected = false;
            IsFooterSelected = false;
            IsFactionSelected = false;
            IsMaxWorkersIconSelected = false;
            IsFrameSelected = false;
            IsInitiativeCostIconSelected = false;
            IsProductionIconSelected = false;
            IsCardTypeIconSelected = false;
            IsAuthorSelected = false;
        }

        switch (element)
        {
            case CardElement.Name: IsNameSelected = !IsNameSelected || !isShiftPressed; break;
            case CardElement.Id: IsIdSelected = !IsIdSelected || !isShiftPressed; break;
            case CardElement.Art: IsArtSelected = !IsArtSelected || !isShiftPressed; break;
            case CardElement.Footer: IsFooterSelected = !IsFooterSelected || !isShiftPressed; break;
            case CardElement.Faction: IsFactionSelected = !IsFactionSelected || !isShiftPressed; break;
            case CardElement.MaxWorkersIcon: IsMaxWorkersIconSelected = !IsMaxWorkersIconSelected || !isShiftPressed; break;
            case CardElement.Frame: IsFrameSelected = !IsFrameSelected || !isShiftPressed; break;
            case CardElement.InitiativeCostIcon: IsInitiativeCostIconSelected = !IsInitiativeCostIconSelected || !isShiftPressed; break;
            case CardElement.ProductionIcon: IsProductionIconSelected = !IsProductionIconSelected || !isShiftPressed; break;
            case CardElement.CardTypeIcon: IsCardTypeIconSelected = !IsCardTypeIconSelected || !isShiftPressed; break;
            case CardElement.Author: IsAuthorSelected = !IsAuthorSelected || !isShiftPressed; break;
        }
    }

    public void ClearSelection()
    {
        IsNameSelected = false;
        IsIdSelected = false;
        IsArtSelected = false;
        IsFooterSelected = false;
        IsFactionSelected = false;
        IsMaxWorkersIconSelected = false;
        IsFrameSelected = false;
        IsInitiativeCostIconSelected = false;
        IsProductionIconSelected = false;
        IsCardTypeIconSelected = false;
        IsAuthorSelected = false;
    }

    [RelayCommand]
    private void AddSetCode()
    {
        if (string.IsNullOrWhiteSpace(NewSetCode)) return;
        if (!SetCodes.Any(s => s.Equals(NewSetCode, StringComparison.OrdinalIgnoreCase)))
        {
            SetCodes.Add(NewSetCode);
            SelectedSetCode = NewSetCode;
        }
        NewSetCode = string.Empty;
    }


    public IReadOnlyList<string> NewCardTypes { get; } = new List<string> { "Terrain", "Worker" };

    [ObservableProperty] private string? _selectedNewCardType = "Terrain";

    [RelayCommand]
    private void CreateCard()
    {
        if (string.IsNullOrEmpty(SelectedSetCode)) return;
        int maxNumber = 0;
        string prefix = $"{SelectedSetCode}.";
        foreach (var card in Cards)
        {
            if (card.Id.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                if (int.TryParse(card.Id.Substring(prefix.Length), out int num) && num > maxNumber) maxNumber = num;
            }
        }

        Card newCard;

        if (SelectedNewCardType == "Worker")
        {
            newCard = new WorkerCard
            {
                Id = $"{SelectedSetCode}.{maxNumber + 1:0000}",
                Name = "Nowy Robotnik",
                Faction = Faction.Neutral
            };
        }
        else // Domyślnie Terrain
        {
            newCard = new TerrainCard
            {
                Id = $"{SelectedSetCode}.{maxNumber + 1:0000}",
                Name = "Nowy Teren",
                Faction = Faction.Neutral,
                TerrainType = TerrainType.Plains
            };
        }

        Cards.Add(newCard);
        SelectedCard = newCard;
        ClearSelection();
    }
}