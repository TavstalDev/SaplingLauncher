using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace Tavstal.SaplingLauncher.Desktop.Models.Config;

/// <summary>
///     Holds the keys used to protect saved account data on each platform.
/// </summary>
public class KeysData
{
    /// <summary>
    ///     Gets or initializes the extra bytes used by Windows data protection.
    /// </summary>
    [JsonPropertyName("WindowsEntropy")]
    public byte[] WindowsEntropy { get; init; }

    /// <summary>
    ///     Gets or initializes the key used on Linux.
    /// </summary>
    [JsonPropertyName("LinuxKey")]
    public byte[] LinuxKey { get; init; }

    /// <summary>
    ///     Gets or initializes the key used on macOS.
    /// </summary>
    [JsonPropertyName("MacKey")]
    public byte[] MacKey { get; init; }

    /// <summary>
    ///     Creates new random keys for all platforms.
    /// </summary>
    public KeysData()
    {
        WindowsEntropy = RandomString(32);
        LinuxKey = RandomString(32);
        MacKey = RandomString(32);
    }

    /// <summary>
    ///     Creates keys data from saved values.
    /// </summary>
    /// <param name="windowsEntropy">The saved Windows entropy bytes.</param>
    /// <param name="linuxKey">The saved Linux key.</param>
    /// <param name="macKey">The saved macOS key.</param>
    public KeysData(byte[] windowsEntropy, byte[] linuxKey, byte[] macKey)
    {
        WindowsEntropy = windowsEntropy;
        LinuxKey = linuxKey;
        MacKey = macKey;
    }

    private static byte[] RandomString(int length)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return Encoding.UTF8.GetBytes([
            .. Enumerable.Repeat(chars, length)
                .Select(s => s[RandomNumberGenerator.GetInt32(s.Length)])
        ]);
    }
}
