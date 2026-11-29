using Avalonia.Controls;
using Avalonia.Interactivity;
using Tavstal.SaplingLauncher.Desktop.Models.DTOs;
using Tavstal.SaplingLauncher.Desktop.Models.Enums;
using Tavstal.SaplingLauncher.Desktop.Views.Models;

namespace Tavstal.SaplingLauncher.Desktop.Views.Pages.Main;

/// <summary>
///     View for the settings page.
/// </summary>
public partial class SettingsPage : UserControl
{
    private Button _selectedSettingsTabButton;

    /// <summary>
    ///     Creates a new instance of the page.
    /// </summary>
    public SettingsPage()
    {
        InitializeComponent();
        _selectedSettingsTabButton = LauncherSettingsBtn;
    }

    private void Language_OnSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is not MainViewModel viewModel)
            return;

        if (sender is not ComboBox { SelectedItem: Language selectedLanguage })
            return;

        viewModel.Config.CoreConfig.Launcher.Language = selectedLanguage.TwoLetterCode;
    }

    private void LauncherSettingsBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        HandleSettingsTabChange(ESettingsTab.Launcher);
    }

    private void MinecraftSettingsBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        HandleSettingsTabChange(ESettingsTab.Minecraft);
    }

    private void JavaSettingsBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        HandleSettingsTabChange(ESettingsTab.Java);
    }

    private void MiscSettingsBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        HandleSettingsTabChange(ESettingsTab.Misc);
    }

    private void HandleSettingsTabChange(ESettingsTab tabType)
    {
        if (DataContext is not MainViewModel viewModel)
            return;

        if (viewModel.CurrentSettingsTab == tabType)
            return;

        viewModel.CurrentSettingsTab = tabType;
        _selectedSettingsTabButton.Classes.Remove("SettingsTabBtnActive");
        _selectedSettingsTabButton = tabType switch
        {
            ESettingsTab.Launcher => LauncherSettingsBtn,
            ESettingsTab.Minecraft => MinecraftSettingsBtn,
            ESettingsTab.Java => JavaSettingsBtn,
            ESettingsTab.Misc => MiscSettingsBtn,
            _ => _selectedSettingsTabButton
        };
        _selectedSettingsTabButton.Classes.Add("SettingsTabBtnActive");
    }
}

