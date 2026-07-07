using System;
using System.IO;
using UnityEngine;

namespace DeskMate
{
    public sealed class SettingsManager : MonoBehaviour
    {
        private const string SettingsFileName = "settings.json";
        private const string SourceDefaultRelativePath = "DeskMate/Settings/default_settings.json";

        public AppSettings Current { get; private set; } = AppSettings.CreateDefault();

        public string PersistentSettingsPath =>
            Path.Combine(Application.persistentDataPath, SettingsFileName);

        private string SourceDefaultSettingsPath =>
            Path.Combine(Application.dataPath, SourceDefaultRelativePath);

        private void Awake()
        {
            Load();
        }

        public AppSettings Load()
        {
            Current = LoadOrCreate(PersistentSettingsPath, SourceDefaultSettingsPath);
            return Current;
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(PersistentSettingsPath));
            File.WriteAllText(PersistentSettingsPath, JsonUtility.ToJson(Current, true));
        }

        public static AppSettings LoadOrCreate(string persistentPath, string defaultPath)
        {
            AppSettings settings = null;

            if (File.Exists(persistentPath))
            {
                settings = FromJson(File.ReadAllText(persistentPath));
            }

            if (settings == null)
            {
                settings = File.Exists(defaultPath)
                    ? FromJson(File.ReadAllText(defaultPath))
                    : AppSettings.CreateDefault();

                WriteSettings(persistentPath, settings);
            }

            settings.Normalize();
            return settings;
        }

        private static AppSettings FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                return JsonUtility.FromJson<AppSettings>(json);
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        private static void WriteSettings(string path, AppSettings settings)
        {
            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(path, JsonUtility.ToJson(settings, true));
        }
    }
}
