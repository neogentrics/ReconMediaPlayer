using Avalonia.Controls;
using ReconMediaPlayer.App.ViewModels;

namespace ReconMediaPlayer.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
