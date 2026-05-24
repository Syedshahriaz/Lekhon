using System;
using System.IO;
using Newtonsoft.Json;

namespace Lekhon.Config;

public class SettingsManager : ISettingsManager
{
    private readonly string _settingsFilePath;

    public AppSettings Current { get; private set; } = new();

    public SettingsManager(string settingsDirectory)
    {
        if (!Directory.Exists(settingsDirectory))
        {
            Directory.CreateDirectory(settingsDirectory);
        }

        _settingsFilePath = Path.Combine(settingsDirectory, "settings.json");
        Load();
    }

    public void Load()
    {
        if (File.Exists(_settingsFilePath))
        {
            try
            {
                var json = File.ReadAllText(_settingsFilePath);
                var loaded = JsonConvert.DeserializeObject<AppSettings>(json);
                if (loaded != null)
                {
                    Current = loaded;
                }
            }
            catch (Exception ex)
            {
                // Fallback to default
                Console.WriteLine($"Error loading settings: {ex.Message}");
                Current = new AppSettings();
            }
        }
        else
        {
            // Create default settings file
            Save();
        }
    }

    public void Save()
    {
        var json = JsonConvert.SerializeObject(Current, Formatting.Indented);
        File.WriteAllText(_settingsFilePath, json);
    }
}
