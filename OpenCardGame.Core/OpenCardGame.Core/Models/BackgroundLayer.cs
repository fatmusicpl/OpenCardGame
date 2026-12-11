using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OpenCardGame.Core.Models; // dostosuj namespace, jeśli jest inny

public class BackgroundLayer : INotifyPropertyChanged
{
    private bool _isVisible = true;
    public bool IsVisible { get => _isVisible; set { if (_isVisible != value) { _isVisible = value; OnPropertyChanged(); } } }

    private double _opacity = 1.0;
    public double Opacity { get => _opacity; set { if (_opacity != value) { _opacity = value; OnPropertyChanged(); } } }

    private string _imagePath;
    public string ImagePath
    {
        get => _imagePath;
        set { if (_imagePath != value) { _imagePath = value; OnPropertyChanged(); } }
    }

    private double _x = 0;
    public double X
    {
        get => _x;
        set { if (_x != value) { _x = value; OnPropertyChanged(); } }
    }

    private double _y = 0;
    public double Y
    {
        get => _y;
        set { if (_y != value) { _y = value; OnPropertyChanged(); } }
    }

    private double _width = 300;
    public double Width
    {
        get => _width;
        set { if (_width != value) { _width = value; OnPropertyChanged(); } }
    }

    private double _height = 420;
    public double Height
    {
        get => _height;
        set { if (_height != value) { _height = value; OnPropertyChanged(); } }
    }

    private int _zIndex = 0;
    public int ZIndex
    {
        get => _zIndex;
        set { if (_zIndex != value) { _zIndex = value; OnPropertyChanged(); } }
    }

    public BackgroundLayer(string imagePath)
    {
        _imagePath = imagePath;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}