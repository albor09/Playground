using System;
using UnityEngine;
using UnityEngine.UI;

class SettingsUI : MonoBehaviour
{
    [SerializeField] private Toggle vsyncCheckbox;
    [SerializeField] private Slider targetFrameRateSlider;


    void Awake()
    {
        vsyncCheckbox.isOn = SettingsManager.Instance.Settings.EnableVsync;
        targetFrameRateSlider.minValue = 30;
        targetFrameRateSlider.maxValue = 240;
        targetFrameRateSlider.value = SettingsManager.Instance.Settings.TargetFrameRate;

        vsyncCheckbox.onValueChanged.AddListener(OnVsyncToggle);
        targetFrameRateSlider.onValueChanged.AddListener(OnTargetFrameRateChange);
    }

    private void OnTargetFrameRateChange(float value)
    {
        SettingsManager.Instance.ChangeSettings(
            settings => settings.TargetFrameRate = (int)value);
    }

    private void OnVsyncToggle(bool value)
    {
        SettingsManager.Instance.ChangeSettings(
            settings => settings.EnableVsync = value);
    }

}