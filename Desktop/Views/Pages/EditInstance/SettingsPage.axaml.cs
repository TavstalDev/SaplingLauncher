using Avalonia.Controls;
using Avalonia.Interactivity;
using Tavstal.BeaconSDK.Models.Accounts;
using Tavstal.SaplingLauncher.Desktop.Models.DTOs.InstanceConfig;
using Tavstal.SaplingLauncher.Desktop.Models.Enums;
using Tavstal.SaplingLauncher.Desktop.Views.Models;

namespace Tavstal.SaplingLauncher.Desktop.Views.Pages.EditInstance;

/// <summary>
///     View for the instance settings page.
/// </summary>
public partial class SettingsPage : UserControl
{
    private Button _selectedSettingsTab;

    /// <summary>
    ///     Creates a new instance of the page.
    /// </summary>
    public SettingsPage()
    {
        InitializeComponent();
        _selectedSettingsTab = JavaSettingsBtn;
    }

    private void OverridenAccount_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is not EditInstanceViewModel vm)
            return;

        if (sender is ComboBox { SelectedItem: Account selectedAccount })
            vm.Settings.InstanceConfig.Misc.AccountId = selectedAccount.Id;
    }

    private void EnvironmentDataGrid_OnRowEditEnded(object? sender, DataGridRowEditEndedEventArgs e)
    {
        if (DataContext is not EditInstanceViewModel vm)
            return;

        if (e.Row.DataContext is not EnvironmentVariable environmentItem)
            return;

        vm.Settings.InstanceConfig.Environment[e.Row.Index] = environmentItem;
    }

    private void AddEnvironmentRow_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not EditInstanceViewModel vm)
            return;
        vm.Settings.InstanceConfig.Environment.Add(new EnvironmentVariable("ENV_VAR", "env_value"));
    }

    private void RemoveEnvironmentRow_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not EditInstanceViewModel vm)
            return;

        if (vm.Settings.SelectedEnvironmentVariableIndex is null or < 0)
            return;

        var index = vm.Settings.SelectedEnvironmentVariableIndex.Value;
        if (index >= vm.Settings.InstanceConfig.Environment.Count)
            return;

        vm.Settings.InstanceConfig.Environment.RemoveAt(index);
    }

    private void ClearEnvironmentTable_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not EditInstanceViewModel vm)
            return;
        vm.Settings.InstanceConfig.Environment.Clear();
    }

    private void JavaSettingsBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        HandleSettingsTabSwitch(EInstanceSettingsTab.Java);
    }

    private void GameSettingsBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        HandleSettingsTabSwitch(EInstanceSettingsTab.Game);
    }

    private void CustomCommandSettingsBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        HandleSettingsTabSwitch(EInstanceSettingsTab.CustomCommand);
    }

    private void EnvironmentSettingsBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        HandleSettingsTabSwitch(EInstanceSettingsTab.Environment);
    }

    private void MiscSettingsBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        HandleSettingsTabSwitch(EInstanceSettingsTab.Misc);
    }

    private void HandleSettingsTabSwitch(EInstanceSettingsTab tab)
    {
        if (DataContext is not EditInstanceViewModel viewModel)
            return;

        if (viewModel.InstanceSettingsTab == tab)
            return;

        viewModel.InstanceSettingsTab = tab;
        _selectedSettingsTab.Classes.Remove("SettingsTabBtnActive");

        _selectedSettingsTab = tab switch
        {
            EInstanceSettingsTab.Java => JavaSettingsBtn,
            EInstanceSettingsTab.Game => GameSettingsBtn,
            EInstanceSettingsTab.CustomCommand => CustomCommandSettingsBtn,
            EInstanceSettingsTab.Environment => EnvironmentSettingsBtn,
            EInstanceSettingsTab.Misc => MiscSettingsBtn,
            _ => _selectedSettingsTab
        };

        _selectedSettingsTab.Classes.Add("SettingsTabBtnActive");
    }
}

