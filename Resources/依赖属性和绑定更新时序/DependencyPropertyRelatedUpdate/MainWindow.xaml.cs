using System.Windows;

namespace DependencyPropertyRelatedUpdate;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        contentRoot.DataContext = _viewModel;
    }

    private readonly MainViewModel _viewModel = new();
}