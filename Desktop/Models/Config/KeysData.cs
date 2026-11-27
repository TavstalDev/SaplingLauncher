using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace Tavstal.KonkordLauncher.Desktop.Models.Config;

public class KeysData
{
    [JsonPropertyName("WindowsEntropy")]
    public byte[] WindowsEntropy { get; init; }

    [JsonPropertyName("LinuxKey")]
    public byte[] LinuxKey { get; init; }

    [JsonPropertyName("MacKey")]
    public byte[] MacKey { get; init; }

    public KeysData()
    {
        WindowsEntropy = RandomString(32);
        LinuxKey = RandomString(32);
        MacKey = RandomString(32);
    }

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
