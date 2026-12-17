using CommunityToolkit.Mvvm.ComponentModel;
using OpenCardGame.Core;
using OpenCardGame.Core.Models;

namespace OpenCardGame.CardMaker.ViewModels;

public partial class LayerItemViewModel : ObservableObject
{
    [ObservableProperty] private bool _isSelected;
    private readonly Card _card;
    public BackgroundLayer? BackgroundLayer { get; }
    public CardElement ElementType { get; }
    public string Name { get; }

    public LayerItemViewModel(Card card, string name, CardElement type, BackgroundLayer? bgLayer = null)
    {
        _card = card;
        Name = name;
        ElementType = type;
        BackgroundLayer = bgLayer;
    }

    // W zależności od tego, czy to tło, czy stały element, pobieramy wartość z odpowiedniego miejsca
    public int ZIndex
    {
        get => BackgroundLayer?.ZIndex ?? GetCardZIndex(ElementType);
        set
        {
            if (BackgroundLayer != null) BackgroundLayer.ZIndex = value;
            else SetCardZIndex(ElementType, value);
            OnPropertyChanged();
        }
    }

    public bool IsVisible
    {
        get => BackgroundLayer?.IsVisible ?? GetCardVisible(ElementType);
        set
        {
            if (BackgroundLayer != null) BackgroundLayer.IsVisible = value;
            else SetCardVisible(ElementType, value);
            OnPropertyChanged();
        }
    }

    public double Opacity
    {
        get => BackgroundLayer?.Opacity ?? GetCardOpacity(ElementType);
        set
        {
            if (BackgroundLayer != null) BackgroundLayer.Opacity = value;
            else SetCardOpacity(ElementType, value);
            OnPropertyChanged();
        }
    }

    private int GetCardZIndex(CardElement type) => type switch
    {
        CardElement.Frame => _card.FrameZIndex,
        CardElement.TitleBox => _card.TitleBoxZIndex,
        CardElement.Name => _card.NameZIndex,
        CardElement.Id => _card.IdZIndex,
        CardElement.Author => _card.AuthorZIndex,
        CardElement.Art => _card.ArtZIndex,
        CardElement.Footer => _card.FooterZIndex,
        CardElement.Faction => _card.FactionZIndex,
        CardElement.MaxWorkersIcon => _card.MaxWorkersZIndex,
        CardElement.InitiativeCostIcon => _card.CostZIndex,
        CardElement.ProductionIcon => _card.ProductionZIndex,
        CardElement.CardTypeIcon => _card.CardTypeZIndex,
        _ => 0
    };

    private void SetCardZIndex(CardElement type, int value)
    {
        switch (type)
        {
            case CardElement.Frame: _card.FrameZIndex = value; break;
            case CardElement.TitleBox: _card.TitleBoxZIndex = value; break;
            case CardElement.Name: _card.NameZIndex = value; break;
            case CardElement.Id: _card.IdZIndex = value; break;
            case CardElement.Author: _card.AuthorZIndex = value; break;
            case CardElement.Art: _card.ArtZIndex = value; break;
            case CardElement.Footer: _card.FooterZIndex = value; break;
            case CardElement.Faction: _card.FactionZIndex = value; break;
            case CardElement.MaxWorkersIcon: _card.MaxWorkersZIndex = value; break;
            case CardElement.InitiativeCostIcon: _card.CostZIndex = value; break;
            case CardElement.ProductionIcon: _card.ProductionZIndex = value; break;
            case CardElement.CardTypeIcon: _card.CardTypeZIndex = value; break;
        }
    }

    private bool GetCardVisible(CardElement type) => type switch
    {
        CardElement.Frame => _card.FrameIsVisible,
        CardElement.TitleBox => _card.TitleBoxIsVisible,
        CardElement.Name => _card.NameIsVisible,
        CardElement.Id => _card.IdIsVisible,
        CardElement.Author => _card.AuthorIsVisible,
        CardElement.Art => _card.ArtIsVisible,
        CardElement.Footer => _card.FooterIsVisible,
        CardElement.Faction => _card.FactionIsVisible,
        CardElement.MaxWorkersIcon => _card.MaxWorkersIsVisible,
        CardElement.InitiativeCostIcon => _card.CostIsVisible,
        CardElement.ProductionIcon => _card.ProductionIsVisible,
        CardElement.CardTypeIcon => _card.CardTypeIsVisible,
        _ => true
    };

    private void SetCardVisible(CardElement type, bool value)
    {
        switch (type)
        {
            case CardElement.Frame: _card.FrameIsVisible = value; break;
            case CardElement.TitleBox: _card.TitleBoxIsVisible = value; break;
            case CardElement.Name: _card.NameIsVisible = value; break;
            case CardElement.Id: _card.IdIsVisible = value; break;
            case CardElement.Author: _card.AuthorIsVisible = value; break;
            case CardElement.Art: _card.ArtIsVisible = value; break;
            case CardElement.Footer: _card.FooterIsVisible = value; break;
            case CardElement.Faction: _card.FactionIsVisible = value; break;
            case CardElement.MaxWorkersIcon: _card.MaxWorkersIsVisible = value; break;
            case CardElement.InitiativeCostIcon: _card.CostIsVisible = value; break;
            case CardElement.ProductionIcon: _card.ProductionIsVisible = value; break;
            case CardElement.CardTypeIcon: _card.CardTypeIsVisible = value; break;
        }
    }
    private double GetCardOpacity(CardElement type) => type switch
    {
        CardElement.Frame => _card.FrameOpacity,
        CardElement.TitleBox => _card.TitleBoxOpacity,
        CardElement.Name => _card.NameOpacity,
        CardElement.Id => _card.IdOpacity,
        CardElement.Author => _card.AuthorOpacity,
        CardElement.Art => _card.ArtOpacity,
        CardElement.Footer => _card.FooterOpacity,
        CardElement.Faction => _card.FactionOpacity,
        CardElement.MaxWorkersIcon => _card.MaxWorkersOpacity,
        CardElement.InitiativeCostIcon => _card.CostOpacity,
        CardElement.ProductionIcon => _card.ProductionOpacity,
        CardElement.CardTypeIcon => _card.CardTypeOpacity,
        _ => 1.0
    };

    private void SetCardOpacity(CardElement type, double value)
    {
        switch (type)
        {
            case CardElement.Frame: _card.FrameOpacity = value; break;
            case CardElement.TitleBox: _card.TitleBoxOpacity = value; break;
            case CardElement.Name: _card.NameOpacity = value; break;
            case CardElement.Id: _card.IdOpacity = value; break;
            case CardElement.Author: _card.AuthorOpacity = value; break;
            case CardElement.Art: _card.ArtOpacity = value; break;
            case CardElement.Footer: _card.FooterOpacity = value; break;
            case CardElement.Faction: _card.FactionOpacity = value; break;
            case CardElement.MaxWorkersIcon: _card.MaxWorkersOpacity = value; break;
            case CardElement.InitiativeCostIcon: _card.CostOpacity = value; break;
            case CardElement.ProductionIcon: _card.ProductionOpacity = value; break;
            case CardElement.CardTypeIcon: _card.CardTypeOpacity = value; break;
        }
    }
}