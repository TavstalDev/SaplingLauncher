using Avalonia.Controls;
using Tavstal.SaplingLauncher.Desktop.Models.Instance;
using Tavstal.SaplingLauncher.Desktop.Views.Models;

namespace Tavstal.SaplingLauncher.Desktop.Views.Pages.EditInstance;

/// <summary>
///     View for the instance servers page.
/// </summary>
public partial class ServersPage : UserControl
{
    /// <summary>
    ///     Creates a new instance of the page.
    /// </summary>
    public ServersPage()
    {
        InitializeComponent();
    }

    private void ServersDataGrid_OnRowEditEnded(object? sender, DataGridRowEditEndedEventArgs e)
    {
        if (DataContext is not EditInstanceViewModel vm)
            return;

        var row = e.Row;
        if (row.DataContext is not ServerModel)
            return;

        vm.Servers.SaveServers();
    }
}

