using UnityEngine;
using UnityEngine.UI;

public class SettingMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject homeMenu;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Text musicText;
    [SerializeField] private Slider effectsSlider;
    [SerializeField] private Text effectsText;

    private void OnEnable()
    {
        musicSlider.SetValueWithoutNotify(AudioManager.Instance.MusicVolume);
        effectsSlider.SetValueWithoutNotify(AudioManager.Instance.EffectsVolume);
        UpdateVolumeText(musicText, musicSlider.value);
        UpdateVolumeText(effectsText, effectsSlider.value);
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        effectsSlider.onValueChanged.AddListener(SetEffectsVolume);
    }

    private void OnDisable()
    {
        musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        effectsSlider.onValueChanged.RemoveListener(SetEffectsVolume);
    }

    private void SetMusicVolume(float value)
    {
        AudioManager.Instance.SetMusicVolume(value);
        UpdateVolumeText(musicText, AudioManager.Instance.MusicVolume);
    }

    private void SetEffectsVolume(float value)
    {
        AudioManager.Instance.SetEffectsVolume(value);
        UpdateVolumeText(effectsText, AudioManager.Instance.EffectsVolume);
    }

    private void UpdateVolumeText(Text label, float value)
    {
        label.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    public void Open()
    {
        homeMenu.SetActive(false);
        gameObject.SetActive(true);
    }

    public void Close()
    {
        homeMenu.SetActive(true);
        gameObject.SetActive(false);
    }
}
