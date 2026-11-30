using System;
using System.IO;
using Tavstal.BeaconSDK.Models.Accounts;
using Tavstal.BeaconSDK.Services.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Constants;
using Tavstal.SaplingLauncher.Desktop.Models.DTOs;
using Tavstal.SaplingLauncher.Desktop.Services.Presentation.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Services.Storage;

namespace Tavstal.SaplingLauncher.Desktop.Models.Domain;

/// <summary>
///     An account shown in the launcher, with a flag that marks it as selected.
/// </summary>
public class AccountModel : Account
{
    /// <summary>
    ///     Creates an account model from an existing account.
    /// </summary>
    /// <param name="account">The account to copy.</param>
    /// <param name="isSelected">Whether the account is selected.</param>
    /// <param name="encryptionService">The service used to read the protected tokens.</param>
    public AccountModel(Account account, bool isSelected, IEncryptionService encryptionService,
        ILauncherStore launcherStore, IBitmapService bitmapService)
    {
        Id = account.Id;
        Uuid = account.Uuid;
        DisplayName = account.DisplayName;
        Type = account.Type;
        AccessTokenExpireDate = account.AccessTokenExpireDate;
        Skins = account.Skins;
        MojangProfile = account.MojangProfile;
        SetAccessToken(account.GetAccessToken(encryptionService), encryptionService);
        SetRefreshToken(account.GetRefreshToken(encryptionService), encryptionService);
        IsSelected = isSelected;

        var settings = launcherStore.GetSettings()!;
        var skinsDir = Path.Combine(settings.Launcher.CacheDirectoryPath, "skins");
        var path = Path.Combine(skinsDir, account.Id, "head.png");
        Avatar = File.Exists(path) ? bitmapService.GetBitmap(path, BitmapSizes.AccountAvatar) : new BitmapEntry(null, null);
    }

    /// <summary>
    ///     Gets or sets a value that indicates whether the account is selected.
    /// </summary>
    public bool IsSelected { get; set; }

    public BitmapEntry Avatar { get; set; }

    public void Dispose(IBitmapService bitmapService)
    {
        Avatar.Dispose(bitmapService);
    }
}
