using System.Windows;
using Lekhon.UI.ViewModels;

namespace Lekhon.UI;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}