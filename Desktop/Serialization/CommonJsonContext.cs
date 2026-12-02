using System.Collections.Generic;
using System.Text.Json.Serialization;
using Tavstal.SaplingLauncher.Desktop.Models.Config;
using Tavstal.SaplingLauncher.Desktop.Models.DTOs;
using Tavstal.SaplingLauncher.Desktop.Models.DTOs.Config;
using Tavstal.SaplingLauncher.Desktop.Models.DTOs.MetaCache;
using Tavstal.SaplingLauncher.Desktop.Models.DTOs.Patch;

namespace Tavstal.SaplingLauncher.Desktop.Serialization;

/// <summary>
///     Source generation context for JSON serialization/deserialization of common models.
/// </summary>
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(Dictionary<string, bool>))]
[JsonSerializable(typeof(KeysData))]
[JsonSerializable(typeof(CoreConfig))]
[JsonSerializable(typeof(AccountData))]
[JsonSerializable(typeof(Instance))]
[JsonSerializable(typeof(List<Instance>))]
[JsonSerializable(typeof(InstanceResource))]
[JsonSerializable(typeof(List<InstanceResource>))]
[JsonSerializable(typeof(PatchNote))]
[JsonSerializable(typeof(List<PatchNote>))]
[JsonSerializable(typeof(MetaCache))]
[JsonSerializable(typeof(List<MetaCache>))]
[JsonSerializable(typeof(MetaCache[]))]
[JsonSourceGenerationOptions(WriteIndented = true, IgnoreReadOnlyProperties = true, IgnoreReadOnlyFields = true)]
public partial class CommonJsonContext : JsonSerializerContext;
