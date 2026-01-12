using UnityEngine;
using UnityEngine.UI;

public class UISetting : UICanvas
{
    [Header("Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Fill Images")]
    [SerializeField] private Image musicFillImage;
    [SerializeField] private Image sfxFillImage;

    private void Start()
    {
        InitializeVolume();
        SetupSliders();
    }

    private void InitializeVolume()
    {
        // Lấy volume hiện tại từ SoundManager
        float musicVol = SoundManager.Instance.GetMusicVolume();
        float sfxVol = SoundManager.Instance.GetSFXVolume();

        if (musicSlider != null)
            musicSlider.value = musicVol;

        if (sfxSlider != null)
            sfxSlider.value = sfxVol;

        if (musicFillImage != null)
            musicFillImage.fillAmount = musicVol;

        if (sfxFillImage != null)
            sfxFillImage.fillAmount = sfxVol;
    }

    private void SetupSliders()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.AddListener(OnSFXSliderChanged);
    }

    public void OnMusicSliderChanged(float value)
    {
        SoundManager.Instance.SetMusicVolume(value);

        if (musicFillImage != null)
            musicFillImage.fillAmount = value;
    }

    public void OnSFXSliderChanged(float value)
    {
        SoundManager.Instance.SetSFXVolume(value);

        if (sfxFillImage != null)
            sfxFillImage.fillAmount = value;
    }

    public void Back()
    {
        UIManager.Instance.EnableSettingPanel(false);
        UIManager.Instance.EnableHome(true);
        
        SoundManager.Instance.PlayVFXSound(1);
        
    }
}
