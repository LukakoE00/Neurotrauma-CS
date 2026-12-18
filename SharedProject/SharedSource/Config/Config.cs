using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Barotrauma;
using MoonSharp.Interpreter;

namespace Neurotrauma
{
    public enum ConfigEntryType
    {
        Category,
        Float,
        Bool,
        String,
        Integer
    }

    public class ConfigEntry
    {
        public LocalizedString? Name;
        public ConfigEntryType Type;
        public object? Default;
        public object? Value;
        public float[]? Range;
        public bool Group;
        public bool Resettable;
        public LocalizedString? Description;
        public LocalizedString? Style;
        public float Boxsize;
        public bool NoMLTB;
        public string? Page;
        public string? Expansion;
        public bool? IsClientside = false;
    }

    public class ConfigExpansion
    {
        public string? Name;
        public Dictionary<string, ConfigEntry>? ConfigData;
    }

    public static partial class NTConfig
    {
        public static Dictionary<string, ConfigEntry> Entries = new Dictionary<string, ConfigEntry>();
        public static List<ConfigExpansion> Expansions = new List<ConfigExpansion>();

        private static ConfigEntryType StringToConfigEntry(string Type)
        {
            switch (Type)
            {
                case "category":
                    return ConfigEntryType.Category;
                case "float":
                    return ConfigEntryType.Float;
                case "integer":
                    return ConfigEntryType.Integer;
                case "bool":
                    return ConfigEntryType.Bool;
                case "string":
                    return ConfigEntryType.String;
                default:
                    return ConfigEntryType.Category;
            }
        }

        // This translates the Lua config options so the C# GUI can use them.
        public static void AddConfigOptions(Table Expansion)
        {
            ConfigExpansion LuaExpansion = new() { Name = Expansion.Get("Name").IsNil() ? "Unknown" : Expansion.Get("Name").String, ConfigData = new Dictionary<string, ConfigEntry>() };
            DynValue ConfigDataValue = Expansion.Get("ConfigData");

            if (ConfigDataValue.IsNil() || ConfigDataValue.Type != DataType.Table) return;

            foreach (TablePair Kvp in ConfigDataValue.Table.Pairs)
            {
                if (Kvp.Value.Type != DataType.Table) continue;

                ConfigEntry Entry = new();
                Table SubInfo = Kvp.Value.Table;

                // So, Lua tables get wrapped by DynValue (as far as I understand it) because Lua tables are just 'throw whatever the fuck we want' in there type beats.
                // To actually use it, we have to force-convert the entries into the fields we have up above so the client's GUI script can interpret them.
                foreach (TablePair Pair in SubInfo.Pairs)
                {
                    if (Pair.Key == null) continue;

                    string Key = Pair.Key.String;

                    if (Key.Equals("type", StringComparison.OrdinalIgnoreCase) || Key.Equals("page", StringComparison.OrdinalIgnoreCase)) continue;

                    FieldInfo? Field = typeof(ConfigEntry).GetFields().FirstOrDefault(F => string.Equals(F.Name, Key, StringComparison.OrdinalIgnoreCase));
                    if (Field == null) continue;

                    DynValue Dyn = Pair.Value;

                    // Localized String!
                    if (Field.FieldType == typeof(LocalizedString))
                    {
                        if (Dyn.Type == DataType.String)
                        {
                            Field.SetValue(Entry, TextManager.Get(Dyn.String).Fallback(Dyn.String));
                        }
                        else if (Dyn.Type == DataType.UserData && Dyn.UserData.Object is LocalizedString Localized)
                        {
                            Field.SetValue(Entry, Localized);
                        }
                    }
                    // String!
                    else if (Field.FieldType == typeof(string))
                    {
                        Field.SetValue(Entry, Dyn.String);
                    }
                    // Bool!
                    else if (Field.FieldType == typeof(bool))
                    {
                        Field.SetValue(Entry, Dyn.Boolean);
                    }
                    // Float / Scalar!
                    else if (Field.FieldType == typeof(float))
                    {
                        Field.SetValue(Entry, (float)Dyn.Number);
                    }
                    // Floats but in a table! (Think the Ranges)
                    else if (Field.FieldType == typeof(float[]) && Dyn.Type == DataType.Table)
                    {
                        Field.SetValue(Entry, Dyn.Table.Pairs.Select(P => (float)P.Value.Number).ToArray());
                    }
                    // Whatever else may appear!
                    else if (Field.FieldType == typeof(object))
                    {
                        Field.SetValue(Entry, Dyn.Type switch
                        {
                            DataType.Number => (float)Dyn.Number,
                            DataType.Boolean => Dyn.Boolean,
                            DataType.String => Dyn.String,
                            DataType.Table => Dyn.Table.Pairs.Select(P => P.Value.ToObject()).ToList(),
                            _ => null
                        });
                    }
                }

                // Types! (Think Categories)
                DynValue TypeValue = SubInfo.Get("type");
                if (!TypeValue.IsNil())
                {
                    Entry.Type = StringToConfigEntry(TypeValue.String);
                }

                Entry.Value = Entry.Default;

                // Page!
                DynValue PageValue = SubInfo.Get("page");
                if (!PageValue.IsNil())
                {
                    Entry.Page = PageValue.String;
                }

                // Name!
                if (!Expansion.Get("Name").IsNil())
                {
                    Entry.Expansion = Expansion.Get("Name").String;
                }

                LuaExpansion.ConfigData.Add(Kvp.Key.String, Entry);
                Entries[Kvp.Key.String] = Entry;
            }

            Expansions.Add(LuaExpansion);
            ApplySavedValues(LuaExpansion.ConfigData.Keys);
        }

        public static void AddConfigOptions(ConfigExpansion Expansion)
        {
            if (Expansions.Any(e => e.Name == Expansion.Name)) return;

            Expansions.Add(Expansion);
            foreach (KeyValuePair<string, ConfigEntry> kvp in Expansion.ConfigData!)
            {
                ConfigEntry entry = kvp.Value;
                entry.Value = entry.Default;
                entry.Expansion = Expansion.Name;
                Entries[kvp.Key] = entry;
            }
            ApplySavedValues(Expansion.ConfigData.Keys);
        }

        // Addons register their options after the startup preset was loaded, which skipped their keys:
        // give the new entries their saved values from the active preset.
        private static void ApplySavedValues(IEnumerable<string> Keys)
        {
            if (!File.Exists(CurrentConfigPath)) return;

            try
            {
                var Saved = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(File.ReadAllText(CurrentConfigPath));
                if (Saved == null) return;

                foreach (string Key in Keys)
                {
                    if (Saved.TryGetValue(Key, out JsonElement Value) && Entries.TryGetValue(Key, out ConfigEntry? Entry))
                    {
                        ConvertJsonValues(Entry, Value);
                    }
                }
            }
            catch (Exception ex)
            {
                HF.PrintError("Error loading saved config values: " + ex.Message);
            }
        }

        // This was used twice before, now its a helper. Convert the values from a stored config preset into usable types.
        private static void ConvertJsonValues(ConfigEntry entry, JsonElement value)
        {
            switch (entry.Type)
            {
                case ConfigEntryType.Bool:
                    entry.Value = value.GetBoolean();
                    break;

                case ConfigEntryType.Float:
                    entry.Value = (float)value.GetDouble();
                    break;

                case ConfigEntryType.Integer:
                    entry.Value = value.GetInt32();
                    break;

                case ConfigEntryType.String:
                    if (entry.Default is List<string> || value.ValueKind == JsonValueKind.Array)
                    {
                        entry.Value = value.EnumerateArray().Select(e => e.GetString()).ToList();
                    }
                    else
                    {
                        entry.Value = value.GetString();
                    }
                    break;
            }
        }

        public static void LoadConfig(string? path = null)
        {
            string TargetPath = path ?? DefaultConfigFilePath;

            if (!File.Exists(TargetPath))
            {
                return;
            }

            try
            {
                var readConfig = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(File.ReadAllText(TargetPath));
                if (readConfig == null)
                {
                    return;
                }

                foreach (KeyValuePair<string, JsonElement> kvp in readConfig)
                {
                    if (Entries.TryGetValue(kvp.Key, out ConfigEntry? entry))
                    {
                        ConvertJsonValues(entry, kvp.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                HF.PrintError("Error loading config: " + ex.Message);
            }
        }

        public static string SaveConfig(string? TargetPath = null)
        {
            TargetPath = TargetPath ?? CurrentConfigPath;

            if (IsDefaultPreset(TargetPath))
            {
                string OriginalName = Path.GetFileNameWithoutExtension(TargetPath);
                TargetPath = GetPresetFilePath(OriginalName + " - Local Copy");
                SetActivePath(TargetPath);
            }

#if CLIENT
            if (IsDefaultPreset(TargetPath) && HF.GameIsMultiplayer() && GameMain.Client.IsServerOwner)
            {
                return TargetPath;
            }
#endif

            Dictionary<string, object> tableToSave = new Dictionary<string, object>(Entries.Count);
            foreach (KeyValuePair<string, ConfigEntry> kvp in Entries)
            {
                if (kvp.Value.Type != ConfigEntryType.Category)
                {
                    tableToSave[kvp.Key] = kvp.Value.Value;
                }
            }

            try
            {
                string? TargetDirectory = Path.GetDirectoryName(TargetPath);
                if (!string.IsNullOrEmpty(TargetDirectory) && !Directory.Exists(TargetDirectory))
                {
                    Directory.CreateDirectory(TargetDirectory);
                }

                string json = JsonSerializer.Serialize(tableToSave, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(TargetPath, json);
            }
            catch (Exception ex)
            {
                HF.PrintError("Error saving config: " + ex.Message);
            }

            return TargetPath;
        }

        public static void ResetConfig(bool ClientsideOnly = false)
        {
            foreach (var kvp in Entries)
            {
                ConfigEntry entry = kvp.Value;

                if (entry.Type == ConfigEntryType.Category)
                {
                    continue;
                }

                if (ClientsideOnly && entry.IsClientside != true)
                {
                    continue;
                }

                entry.Value = entry.Default;
            }
        }

        // GO MY GETS!!!!!!!!
        // Lua get!
        public static object? Get(string key, object? defaultValue = null)
        {
            if (Entries.TryGetValue(key, out ConfigEntry? entry) && entry.Value != null)
            {
                return entry.Value;
            }

            return defaultValue;
        }

        // Be sneaky and hide the functions from Lua so it stops trying to use an Overload and break
        [MoonSharpHidden]
        public static bool Get(string key, bool defaultValue)
        {
            if (Entries.TryGetValue(key, out ConfigEntry? entry))
            {
                if (entry.Value == null) return defaultValue;
                if (entry.Value is bool) return (bool)entry.Value;
            }

            return defaultValue;
        }

        [MoonSharpHidden]
        public static float Get(string key, float defaultValue)
        {
            if (Entries.TryGetValue(key, out ConfigEntry? entry))
            {
                if (entry.Value == null) return defaultValue;
                if (entry.Value is float) return (float)entry.Value;
            }
            return defaultValue;
        }

        [MoonSharpHidden]
        public static int Get(string key, int defaultValue)
        {
            if (Entries.TryGetValue(key, out ConfigEntry? entry))
            {
                if (entry.Value == null) return defaultValue;
                if (entry.Value is int i) return i;
                if (entry.Value is float f) return (int)f;
            }
            return defaultValue;
        }

        [MoonSharpHidden]
        public static string Get(string key, string defaultValue)
        {
            if (Entries.TryGetValue(key, out ConfigEntry? entry))
            {
                if (entry.Value == null) return defaultValue;
                if (entry.Value is string) return (string)entry.Value;
            }
            return defaultValue;
        }

        [MoonSharpHidden]
        public static double Get(string key, double defaultValue)
        {
            if (Entries.TryGetValue(key, out ConfigEntry? entry))
            {
                if (entry.Value == null) return defaultValue;
                if (entry.Value is double) return (double)entry.Value;
            }
            return defaultValue;
        }

        [MoonSharpHidden]
        public static List<string> Get(string key, List<string> defaultValue)
        {
            if (Entries.TryGetValue(key, out ConfigEntry? entry))
            {
                if (entry.Value == null) return defaultValue;
                if (entry.Value is List<string>) return (List<string>)entry.Value;
            }
            return defaultValue;
        }

        [MoonSharpHidden]
        public static IEnumerable<string> Get(string key, IEnumerable<string> defaultValue)
        {
            if (Entries.TryGetValue(key, out ConfigEntry? entry))
            {
                if (entry.Value == null) return defaultValue;
                if (entry.Value is IEnumerable<string>) return (IEnumerable<string>)entry.Value;
            }
            return defaultValue;
        }

        [MoonSharpHidden]
        public static object? Get(string key)
        {
            if (Entries.TryGetValue(key, out ConfigEntry? entry))
            {
                if (entry.Value == null) return null;
                if (entry.Value is object) return (object)entry.Value;
            }
            return null;
        }

        public static void Set(string key, object value)
        {
            if (Entries.ContainsKey(key))
            {
                Entries[key].Value = value;
            }
        }
    }
}