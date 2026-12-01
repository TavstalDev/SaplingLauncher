using System.Reactive;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ReactiveUI.Binding;
using Tavstal.SaplingLauncher.Desktop.Models.Avalonia;
using Tavstal.SaplingLauncher.Desktop.Models.Enums;

namespace Tavstal.SaplingLauncher.Desktop.Views.Dialogs.Models;

/// <summary>
///     ViewModel for the alert dialog window.
/// </summary>
public partial class AlertViewModel : LauncherObservableObject
{
    [ObservableProperty]
    private string _getIconColor;

    /// <summary>
    ///     Creates a new alert view model and configures its icon/color based on the supplied type.
    /// </summary>
    public AlertViewModel()
    {
        Title = "Design Time Title";
        Message = "This is a design time message.";
        AlertType = EAlertType.Info;
        GetIcon = string.Empty;
        GetIconColor = string.Empty;
    }

    /// <summary>
    ///     Creates a new alert view model with the given title, message, and type.
    /// </summary>
    /// <param name="title">The title of the alert.</param>
    /// <param name="message">The message shown in the alert.</param>
    /// <param name="type">The alert type, which sets its look and behavior.</param>
    public AlertViewModel(string title, string message, EAlertType type)
    {
        Title = title;
        Message = message;
        AlertType = type;

        switch (AlertType)
        {
            case EAlertType.Success:
                GetIcon = "\uf058";
                _getIconColor = "success";
                break;
            case EAlertType.Warning:
                GetIcon = "\uf071";
                _getIconColor = "warning";
                HasCancelButton = true;
                break;
            case EAlertType.Error:
                GetIcon = "\uf06a";
                _getIconColor = "error";
                HasCancelButton = true;
                break;
            case EAlertType.Confirm:
                GetIcon = "\uf059";
                _getIconColor = "confirm";
                HasCancelButton = true;
                break;
            default:
            case EAlertType.Info:
                GetIcon = "\uf05a";
                _getIconColor = "info";
                break;
        }
    }

    /// <summary>
    ///     Gets or sets the title of the alert.
    /// </summary>
    [ObservableProperty]
    public partial string Title { get; set; }

    /// <summary>
    ///     Gets or sets the message shown in the alert.
    /// </summary>
    [ObservableProperty]
    public partial string Message { get; set; }

    /// <summary>
    ///     Gets or sets the type of the alert.
    /// </summary>
    [ObservableProperty]
    public partial EAlertType AlertType { get; set; }

    /// <summary>
    ///     Gets or sets the icon shown in the alert.
    /// </summary>
    [ObservableProperty]
    public partial string GetIcon { get; set; }

    /// <summary>
    ///     Gets or sets a value that indicates whether the alert has a cancel button.
    /// </summary>
    [ObservableProperty]
    public partial bool HasCancelButton { get; set; }

    #region Interactions

    /// <summary>
    ///     Interaction that asks the view to close the window.
    /// </summary>
    public Interaction<Unit, Unit> CloseWindowInteraction { get; } = new();

    /// <summary>
    ///     Interaction that asks the view to close the window after confirmation.
    /// </summary>
    public Interaction<Unit, Unit> ClickYesInteraction { get; } = new();

    #endregion

    #region Window Commands

    /// <summary>
    ///     Requests the view to close the window.
    /// </summary>
    [RelayCommand]
    private async Task CloseWindow()
    {
        await CloseWindowInteraction.Handle(Unit.Default);
    }

    /// <summary>
    ///     Signals that the user clicked the confirmation ("Yes") button.
    /// </summary>
    [RelayCommand]
    private async Task YesButtonClick()
    {
        await ClickYesInteraction.Handle(Unit.Default);
    }

    #endregion
}
