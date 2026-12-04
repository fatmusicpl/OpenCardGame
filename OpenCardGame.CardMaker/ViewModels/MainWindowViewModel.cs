using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OpenCardGame.Core;

namespace OpenCardGame.CardMaker.ViewModels;

public enum CardElement { None, Name, Id, Art, Footer, Faction, MaxWorkersIcon, Frame, TitleBox }

public record ColorOption(string Name, string Hex);


public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private ObservableCollection<Card> _cards;
    [ObservableProperty] private Card? _selectedCard;

    // --- WŁAŚCIWOŚCI PANELI (POZYCJA I ROZMIAR) ---
    [ObservableProperty] private double _propsPanelX = 10;
    [ObservableProperty] private double _propsPanelY = 10;
    [ObservableProperty] private double _propsPanelWidth = 380;
    [ObservableProperty] private double _propsPanelHeight = 450;

    [ObservableProperty] private double _graphicPanelX = 10;
    [ObservableProperty] private double _graphicPanelY = 420;
    [ObservableProperty] private double _graphicPanelWidth = 380;
    [ObservableProperty] private double _graphicPanelHeight = 450;

    // Stany zaznaczenia
    [ObservableProperty] private bool _isNameSelected;
    [ObservableProperty] private bool _isIdSelected;
    [ObservableProperty] private bool _isArtSelected;
    [ObservableProperty] private bool _isFooterSelected;
    [ObservableProperty] private bool _isFactionSelected;
    [ObservableProperty] private bool _isMaxWorkersIconSelected;
    [ObservableProperty] private bool _isFrameSelected;

    public ObservableCollection<string> SetCodes { get; } = new() { "Base2027", "Ext2027" };
    [ObservableProperty] private string? _selectedSetCode;
    [ObservableProperty] private string? _newSetCode;

    public IReadOnlyList<Faction> Factions { get; } = Enum.GetValues<Faction>();
    public IReadOnlyList<TerrainType> TerrainTypes { get; } = Enum.GetValues<TerrainType>();
    public IReadOnlyList<BackgroundOption> BackgroundOptions { get; } = Enum.GetValues<BackgroundOption>();
    public IReadOnlyList<CardType> CardTypes { get; } = Enum.GetValues<CardType>();

    public IReadOnlyList<string> AvailableColors { get; } = new List<string>
    {
        "#FFFFFF", // Biały
        "#000000", // Czarny
        "#FFD700", // Złoty
        "#C0C0C0", // Srebrny
        "#FF4C4C", // Czerwony
        "#4C9AFF", // Niebieski
        "#4CFF4C"  // Zielony
    };

    // Lista ramek (podmień nazwy na swoje pliki z Core/Assets/Frames)
    public IReadOnlyList<string> AvailableFrames { get; } = new List<string>
    {
        "None", "Neutral1.png", "Neutral2.png", "Neutral3.png"
    };

    public IReadOnlyList<string> AvailableTitleBoxes { get; } = new List<string>
    {
        "None", "Neutral1.png",  // Wpisz nazwy swoich plików
    };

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

    public MainWindowViewModel()
    {
        Cards = new ObservableCollection<Card>();
        SelectedSetCode = SetCodes.FirstOrDefault();
    }

    public bool IsElementSelected(CardElement element) => element switch
    {
        CardElement.Name => IsNameSelected,
        CardElement.Id => IsIdSelected,
        CardElement.Art => IsArtSelected,
        CardElement.Footer => IsFooterSelected,
        CardElement.Faction => IsFactionSelected,
        CardElement.MaxWorkersIcon => IsMaxWorkersIconSelected,
        CardElement.Frame => IsFrameSelected,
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
        var newCard = new TerrainCard { Id = $"{SelectedSetCode}.{maxNumber + 1:0000}", Name = "Nowy Teren", Faction = Faction.Neutral, TerrainType = TerrainType.Plains };
        Cards.Add(newCard);
        SelectedCard = newCard;
        ClearSelection();
    }
}