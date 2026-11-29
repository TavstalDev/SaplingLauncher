using Avalonia.Controls;
using Tavstal.SaplingLauncher.Desktop.Models.Instance;
using Tavstal.SaplingLauncher.Desktop.Views.Models;

namespace Tavstal.SaplingLauncher.Desktop.Views.Pages.EditInstance;

/// <summary>
///     View for the instance resource packs page.
/// </summary>
public partial class ResourcePacksPage : UserControl
{
    /// <summary>
    ///     Creates a new instance of the page.
    /// </summary>
    public ResourcePacksPage()
    {
        InitializeComponent();
    }

    private void ResourcePacksDataGrid_OnCellEditEnded(object? sender, DataGridCellEditEndedEventArgs e)
    {
        if (DataContext is not EditInstanceViewModel vm)
            return;

        var row = e.Row;
        if (row.DataContext is not ResourceBaseModel)
            return;

        vm.ResourcePacks.SaveResourcePacks();
    }
}

