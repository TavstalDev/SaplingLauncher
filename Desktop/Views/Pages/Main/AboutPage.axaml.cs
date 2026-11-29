using Avalonia.Controls;
using Avalonia.Interactivity;
using Tavstal.SaplingLauncher.Desktop.Models.Enums;
using Tavstal.SaplingLauncher.Desktop.Views.Models;

namespace Tavstal.SaplingLauncher.Desktop.Views.Pages.Main;

/// <summary>
///     View for the about page.
/// </summary>
public partial class AboutPage : UserControl
{
    private Button _selectedAboutTabButton;

    /// <summary>
    ///     Creates a new instance of the page.
    /// </summary>
    public AboutPage()
    {
        InitializeComponent();
        _selectedAboutTabButton = AboutInfoBtn;
    }

    private void AboutInfoBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        HandleAboutTabChange(EAboutTab.About);
    }

    private void CreditsInfoBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        HandleAboutTabChange(EAboutTab.Credits);
    }

    private void LicenseInfoBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        HandleAboutTabChange(EAboutTab.License);
    }

    private void HandleAboutTabChange(EAboutTab tabType)
    {
        if (DataContext is not MainViewModel viewModel)
            return;

        if (viewModel.CurrentAboutTab == tabType)
            return;

        viewModel.CurrentAboutTab = tabType;
        _selectedAboutTabButton.Classes.Remove("SettingsTabBtnActive");
        _selectedAboutTabButton = tabType switch
        {
            EAboutTab.About => AboutInfoBtn,
            EAboutTab.Credits => CreditsInfoBtn,
            EAboutTab.License => LicenseInfoBtn,
            _ => _selectedAboutTabButton
        };
        _selectedAboutTabButton.Classes.Add("SettingsTabBtnActive");
    }
}

