using Avalonia.Controls;
using OpenCardGame.CardMaker.ViewModels;

namespace OpenCardGame.CardMaker.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Closing += MainWindow_Closing;
    }

    private void MainWindow_Closing(object? sender, WindowClosingEventArgs e)
    {
        // Auto-zapis przy zamykaniu okna
        if (DataContext is MainWindowViewModel vm)
        {
            vm.SaveCards();
        }
    }
}