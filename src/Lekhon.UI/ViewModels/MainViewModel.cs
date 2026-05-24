using CommunityToolkit.Mvvm.ComponentModel;
using Lekhon.Config;
using Lekhon.Fonts;
using Lekhon.Layouts;
using System.Collections.ObjectModel;

namespace Lekhon.UI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ISettingsManager _settingsManager;
    private readonly ILayoutManager _layoutManager;
    private readonly IFontManager _fontManager;

    [ObservableProperty]
    private ObservableCollection<string> _availableLayouts = new();

    [ObservableProperty]
    private ObservableCollection<string> _availableFonts = new();

    [ObservableProperty]
    private string _selectedLayout = "";

    [ObservableProperty]
    private string _selectedFont = "";

    public MainViewModel(ISettingsManager settingsManager, ILayoutManager layoutManager, IFontManager fontManager)
    {
        _settingsManager = settingsManager;
        _layoutManager = layoutManager;
        _fontManager = fontManager;

        LoadData();
    }

    private void LoadData()
    {
        foreach (var layout in _layoutManager.GetAvailableLayouts())
        {
            AvailableLayouts.Add(System.IO.Path.GetFileName(layout));
        }

        foreach (var font in _fontManager.GetInstalledBanglaFonts())
        {
            AvailableFonts.Add(font);
        }

        SelectedLayout = _settingsManager.Current.ActiveLayout;
        SelectedFont = _settingsManager.Current.SelectedFont;
    }

    partial void OnSelectedLayoutChanged(string value)
    {
        if (string.IsNullOrEmpty(value)) return;
        
        _settingsManager.Current.ActiveLayout = value;
        _settingsManager.Save();
        _layoutManager.LoadLayout(System.IO.Path.Combine("layouts", value));
    }
}
