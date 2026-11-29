using System;
using Avalonia.Data;
using Avalonia.Markup.Xaml;

namespace Tavstal.SaplingLauncher.Desktop.Localization;

/// <summary>
///     Markup extension that loads translated text for use in XAML.
/// </summary>
public class TranslateExtension : MarkupExtension
{
    /// <summary>
    ///     Creates the extension for a translation key.
    /// </summary>
    /// <param name="key">The translation key to look up.</param>
    public TranslateExtension(string key)
    {
        Key = key;
    }

    /// <summary>
    ///     Gets the translation key used to find the text.
    /// </summary>
    public string Key { get; }

    /// <summary>
    ///     Returns a binding that shows the translated text.
    /// </summary>
    /// <param name="serviceProvider">The service provider from XAML.</param>
    /// <returns>A binding to the translated text.</returns>
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        return new Binding { Source = TranslationBindingSource.Instance, Path = $"[{Key}]", Mode = BindingMode.OneWay };
    }
}
