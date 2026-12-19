using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class SettingsController : MonoBehaviour
{
    private Slider VolumeSlider;
    private DropdownField ResolutionDropDown, FPSDropDown;
    private Toggle FullScreenToggle, FPSToggle;
    private Label FPSLabel;

    private readonly List<Vector2Int> resolutions = new List<Vector2Int>();
    private readonly int[] fpsOptions = { 30, 60, 120, 144, 240, -1 };

    private float fpsTimer;
    private int framecount;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        VolumeSlider = root.Q<Slider>("VolumeSlider");
        ResolutionDropDown = root.Q<DropdownField>("ResolutionDropDown");
        FPSDropDown = root.Q<DropdownField>("FPSDropDown");
        FullScreenToggle = root.Q<Toggle>("FullScreenToggle");
        FPSToggle = root.Q<Toggle>("ShowFPSToggle");
        FPSLabel = root.Q<Label>("FPSLabel"); // optional, may be null

        SetupResolutionDropDown();
        SetupFPSDropDown();

        // Read the live values so this always matches what the player set in the menu
        FullScreenToggle.SetValueWithoutNotify(Screen.fullScreen);
        VolumeSlider.SetValueWithoutNotify(AudioListener.volume);
        FPSToggle.SetValueWithoutNotify(PlayerPrefs.GetInt("ShowFPS", 0) == 1);
        ApplyFPSLabel(FPSToggle.value);

        VolumeSlider.RegisterValueChangedCallback(OnVolumeChanged);
        ResolutionDropDown.RegisterValueChangedCallback(OnResolutionChanged);
        FPSDropDown.RegisterValueChangedCallback(OnFPSChanged);
        FullScreenToggle.RegisterValueChangedCallback(OnFullScreenChanged);
        FPSToggle.RegisterValueChangedCallback(OnShowFPSChanged);
    }

    private void OnDisable()
    {
        VolumeSlider.UnregisterValueChangedCallback(OnVolumeChanged);
        ResolutionDropDown.UnregisterValueChangedCallback(OnResolutionChanged);
        FPSDropDown.UnregisterValueChangedCallback(OnFPSChanged);
        FullScreenToggle.UnregisterValueChangedCallback(OnFullScreenChanged);
        FPSToggle.UnregisterValueChangedCallback(OnShowFPSChanged);
    }

    private void Update()
    {
        if (FPSLabel == null || FPSLabel.style.display == DisplayStyle.None) return;

        framecount++;
        fpsTimer += Time.unscaledDeltaTime;
        if (fpsTimer >= 0.5f)
        {
            FPSLabel.text = Mathf.RoundToInt(framecount / fpsTimer) + " FPS";
            framecount = 0;
            fpsTimer = 0f;
        }
    }

    private void ApplyFPSLabel(bool show)
    {
        if (FPSLabel != null)
            FPSLabel.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private void SetupResolutionDropDown()
    {
        var choices = new List<string>();
        resolutions.Clear();

        foreach (var r in Screen.resolutions)
        {
            var size = new Vector2Int(r.width, r.height);
            if (resolutions.Contains(size)) continue;
            resolutions.Add(size);
            choices.Add(r.width + " x " + r.height);
        }

        ResolutionDropDown.choices = choices;
        int current = resolutions.IndexOf(new Vector2Int(Screen.width, Screen.height));
        ResolutionDropDown.SetValueWithoutNotify(
            choices[current >= 0 ? current : resolutions.Count - 1]);
    }

    private void SetupFPSDropDown()
    {
        var choices = new List<string>();
        foreach (int f in fpsOptions)
            choices.Add(f == -1 ? "Unlimited" : f + " FPS");

        FPSDropDown.choices = choices;
        int index = System.Array.IndexOf(fpsOptions, Application.targetFrameRate);
        FPSDropDown.SetValueWithoutNotify(choices[index >= 0 ? index : 1]);
    }

    private void OnResolutionChanged(ChangeEvent<string> evt)
    {
        var size = resolutions[ResolutionDropDown.index];
        Screen.SetResolution(size.x, size.y, Screen.fullScreenMode);
    }

    private void OnFullScreenChanged(ChangeEvent<bool> evt)
    {
        Screen.fullScreenMode = evt.newValue
            ? FullScreenMode.FullScreenWindow
            : FullScreenMode.Windowed;
    }

    private void OnFPSChanged(ChangeEvent<string> evt)
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = fpsOptions[FPSDropDown.index];
    }

    private void OnShowFPSChanged(ChangeEvent<bool> evt)
    {
        PlayerPrefs.SetInt("ShowFPS", evt.newValue ? 1 : 0);
        ApplyFPSLabel(evt.newValue);
    }

    private void OnVolumeChanged(ChangeEvent<float> evt)
    {
        AudioListener.volume = evt.newValue;
    }
}