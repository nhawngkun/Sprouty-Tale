using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIPause : UICanvas
{
    [Header("Buttons")]
    public Button resumeButton;
    public Button resetButton;
    public Button backToLevelSelectButton;

    [Header("📊 Thông tin điểm")]
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI currentScoreText;
    public TextMeshProUGUI recordScoreText;

    public override void Setup()
    {
        base.Setup();

        if (resumeButton != null)
        {
            resumeButton.onClick.RemoveAllListeners();
            resumeButton.onClick.AddListener(OnResumeButtonClicked);
        }

        if (resetButton != null)
        {
            resetButton.onClick.RemoveAllListeners();
            resetButton.onClick.AddListener(OnResetButtonClicked);
        }

        if (backToLevelSelectButton != null)
        {
            backToLevelSelectButton.onClick.RemoveAllListeners();
            backToLevelSelectButton.onClick.AddListener(OnBackToLevelSelectClicked);
        }

        // ✅ FIX: Gọi UpdateScoreInfo ngay khi Setup để đảm bảo text được cập nhật
        UpdateScoreInfo();
    }

    public override void Open()
    {
        base.Open();
        // ✅ Cập nhật lại mỗi khi mở (vì điểm có thể thay đổi)
        UpdateScoreInfo();
    }

    // ✅ CẬP NHẬT THÔNG TIN ĐIỂM
    private void UpdateScoreInfo()
    {
        // ✅ KIỂM TRA NULL SAFETY
        if (LevelManager.Instance == null)
        {
            Debug.LogWarning("⚠️ LevelManager.Instance is null!");
            return;
        }

        int currentLevel = LevelManager.Instance.GetCurrentLevelIndex();
        string levelName = LevelManager.Instance.GetLevelName(currentLevel);

        // Hiển thị tên level
        if (levelText != null)
        {
            if (!string.IsNullOrEmpty(levelName))
            {
                levelText.text = $"{currentLevel + 1}";
            }
            else
            {
                levelText.text = $"{currentLevel + 1}";
            }
            Debug.Log($"✅ UIPause - Level Text: {levelText.text}");
        }
        else
        {
            Debug.LogWarning("⚠️ levelText is null!");
        }

        // ✅ KIỂM TRA GAMEMANAGER
        if (GameManager.Instance != null)
        {
            int currentScore = GameManager.Instance.GetCurrentScore();
            int maxScore = GameManager.Instance.GetMaxScore();
            int record = GameManager.Instance.GetLevelRecord(currentLevel);

            // Điểm hiện tại
            if (currentScoreText != null)
            {
                currentScoreText.text = $"{currentScore}";
                Debug.Log($"✅ UIPause - Current Score: {currentScoreText.text}");
            }
            else
            {
                Debug.LogWarning("⚠️ currentScoreText is null!");
            }

            // Kỷ lục
            if (recordScoreText != null)
            {
                recordScoreText.text = $"{record}";
                Debug.Log($"✅ UIPause - Record: {recordScoreText.text}");
            }
            else
            {
                Debug.LogWarning("⚠️ recordScoreText is null!");
            }
        }
        else
        {
            Debug.LogWarning("⚠️ GameManager.Instance is null!");
        }
    }

    private void OnResumeButtonClicked()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }

        UIManager.Instance.EnablePasue(false);
    }

    private void OnResetButtonClicked()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }

        UIManager.Instance.EnablePasue(false);
        LevelManager.Instance.ReloadCurrentLevel();
    }

    private void OnBackToLevelSelectClicked()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }

        UIManager.Instance.EnablePasue(false);
        LevelManager.Instance.BackToLevelSelect();
    }
}