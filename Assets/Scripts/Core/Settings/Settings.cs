using System;
using System.Runtime.Serialization;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    public SettingsData Settings => _settings ?? SettingsData.Default();
    private SettingsData _settings;

    private const string SETTINGS_KEY = "game_settings";


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        // LoadSettings();

        // ApplySettings();
    }

    void ApplySettings()
    {
        QualitySettings.vSyncCount = Settings.EnableVsync ? 1 : 0;
        Application.targetFrameRate = Settings.TargetFrameRate;
    }

    public void ChangeSettings(Action<SettingsData> modifySettings)
    {
        var newSettings = (SettingsData)Settings.Clone();
        modifySettings(newSettings);
        _settings = newSettings;
        ApplySettings();
        _SaveSettings();
    }

    private void _SaveSettings()
    {
        string json = JsonUtility.ToJson(_settings);
        PlayerPrefs.SetString(SETTINGS_KEY, json);
        PlayerPrefs.Save();
    }

    private void LoadSettings()
    {
        if (PlayerPrefs.HasKey(SETTINGS_KEY))
        {
            string json = PlayerPrefs.GetString(SETTINGS_KEY);
            try
            {
                _settings = JsonUtility.FromJson<SettingsData>(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load settings: {e.Message}");
                _settings = SettingsData.Default();
            }
        }
        else
        {
            _settings = SettingsData.Default();
        }
    }

    [Serializable]
    public class SettingsData : ICloneable
    {
        public bool EnableVsync { get; set; }
        public int TargetFrameRate { get; set; }

        static public SettingsData Default() => new()
        {
            EnableVsync = true,
            TargetFrameRate = 60
        };

        public object Clone()
        {
            return new SettingsData
            {
                EnableVsync = this.EnableVsync,
                TargetFrameRate = this.TargetFrameRate
            };
        }

    }

}