using UnityEngine;
using UnityEngine.UI; 

public class UIhome : UICanvas
{
    [Header("Buttons")]
    public Button playButton;
    public Button settingsButton;
    public Button howToPlayButton;
    public Button resetProgressButton; // ✅ NÚT RESET TOÀN BỘ PROGRESS

    void Start()
    {
        SetupButtons();
    }

    public override void Setup()
    {
        base.Setup();
        SetupButtons();
    }

    private void SetupButtons()
    {
        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(play);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveAllListeners();
            settingsButton.onClick.AddListener(settings);
        }

        if (howToPlayButton != null)
        {
            howToPlayButton.onClick.RemoveAllListeners();
            howToPlayButton.onClick.AddListener(howtoplay);
        }

        if (resetProgressButton != null)
        {
            resetProgressButton.onClick.RemoveAllListeners();
            resetProgressButton.onClick.AddListener(ResetAllProgress);
        }
    }

    public void play()
    {
        UIManager.Instance.EnableHome(false);
        UIManager.Instance.EnableLevelPanel(true);
        
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }
    }

    public void settings()
    {
        UIManager.Instance.EnableHome(false);
        UIManager.Instance.EnableSettingPanel(true);
        
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }
    }

    public void howtoplay()
    {
        UIManager.Instance.EnableHome(false);
        UIManager.Instance.EnableHowToPlay(true);
        
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }
    }

    // ✅ HÀM RESET TOÀN BỘ TIẾN TRÌNH
    public void ResetAllProgress()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }

        Debug.Log("🔄 Resetting all progress...");
        
        // ✅ Reset toàn bộ PlayerPrefs
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        
        // ✅ Unlock lại level đầu tiên
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.UnlockLevel(0);
        }
        
        // ✅ Refresh UI nếu đang mở Level Select
        UIChooseLevel uiLevel = UIManager.Instance.GetUI<UIChooseLevel>();
        if (uiLevel != null && UIManager.Instance.IsUIOpened<UIChooseLevel>())
        {
            uiLevel.RefreshLevelButtons();
        }
        
        Debug.Log("✅ All progress has been reset!");
    }
}