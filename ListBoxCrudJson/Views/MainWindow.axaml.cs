using Avalonia.Controls;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using ListBoxCrudJson.ViewModels;
using ReactiveUI.Avalonia;

namespace ListBoxCrudJson.Views;

public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    public MainWindow()
    {
        InitializeComponent();
    }
}