using System.Diagnostics.CodeAnalysis;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia.Controls;
using ReactiveUI;
using ReactiveUI.Primitives;
using Tavstal.SaplingLauncher.Desktop.Models.Avalonia;
using Tavstal.SaplingLauncher.Desktop.Services.Presentation.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Views.Dialogs.Models;

namespace Tavstal.SaplingLauncher.Desktop.Views.Dialogs;

/// <summary>
///     A dialog window for choosing the version of an instance.
/// </summary>
public partial class InstanceVersionSelectorWindow : LauncherWindow<InstanceVersionSelectorViewModel>
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="InstanceVersionSelectorWindow" /> class for the designer.
    /// </summary>
    public InstanceVersionSelectorWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="InstanceVersionSelectorWindow" /> class
    ///     with the given view model.
    /// </summary>
    /// <param name="viewModel">The view model that holds the window data.</param>
    /// <param name="bitmapService">The service used to load bitmaps.</param>
    [RequiresUnreferencedCode(
        "Trimming may break this functionality if not configured to preserve the necessary members.")]
    public InstanceVersionSelectorWindow(InstanceVersionSelectorViewModel viewModel, IBitmapService bitmapService) :
        base(bitmapService)
    {
        InitializeComponent();
        DataContext = viewModel;

        if (Design.IsDesignMode)
            return;

        this.WhenActivated(disposables =>
        {
            DataContext.CloseWindowInteraction.RegisterHandler(action =>
            {
                Close(action.Input);
                action.SetOutput(Unit.Default);
                return Task.CompletedTask;
            }).DisposeWith(disposables);
        });
    }
}
