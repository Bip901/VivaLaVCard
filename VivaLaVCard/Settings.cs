using System;
using System.Globalization;
using System.IO;
using System.Text.Json.Serialization;
using Avalonia;
using Avalonia.Styling;
using Configson;
using VivaLaVCard.Util;

namespace VivaLaVCard;

[JsonSerializable(typeof(Settings))]
partial class SettingsJsonSerializerContext : JsonSerializerContext { }

public class Settings
{
    private const string AppDataDirectoryName = "VivaLaVCard";
    private const string FileName = "settings.json";

    public static Settings Instance => _settings ??= Load();
    private static Settings? _settings;

    public enum ThemeEnum
    {
        FollowSystem = 0,
        Light,
        Dark,
    }

    public enum LanguageEnum
    {
        FollowSystem = 0,
        EnglishUS,
        Hebrew,
    }

    public ThemeEnum Theme { get; set; } = ThemeEnum.FollowSystem;

    public LanguageEnum Language { get; set; } = LanguageEnum.FollowSystem;

    public MapsProvider MapsProvider { get; set; } = MapsProvider.OpenStreetMap;

    public string? CustomMapsSearchUrl { get; set; }

    public string[]? StartupPaths { get; set; }

    static Settings()
    {
        ConfigurationIO.SetBaseDirectory(AppDataDirectoryName, RelativePathType.RelativeToAppData);
        ConfigurationIO.JsonSerializerOptions = new() { TypeInfoResolver = new SettingsJsonSerializerContext() };
    }

    private static Settings Load()
    {
        Settings result;
        try
        {
            result = ConfigurationIO.Load<Settings>(FileName);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException)
        {
            result = GetDefault();
        }
        return result;
    }

    private static Settings GetDefault()
    {
        return new Settings();
    }

    public void Apply()
    {
        Application
            .Current
            ?.RequestedThemeVariant = Theme switch
            {
                ThemeEnum.Light => ThemeVariant.Light,
                ThemeEnum.Dark => ThemeVariant.Dark,
                _ => ThemeVariant.Default,
            };
        // Deliberately not apply language because it only affects newly created views. Do it only on startup.
    }

    public void ApplyLanguage()
    {
        string newLangCode;
        switch (Language)
        {
            default:
            case LanguageEnum.FollowSystem:
                // Leave it be
                return;
            case LanguageEnum.EnglishUS:
                newLangCode = "en";
                break;
            case LanguageEnum.Hebrew:
                newLangCode = "he";
                break;
        }
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(
            newLangCode
        );
    }

    public void Save()
    {
        ConfigurationIO.Save(this, FileName);
    }
}
