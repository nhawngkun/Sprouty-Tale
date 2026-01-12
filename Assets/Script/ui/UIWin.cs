using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class UIWin : UICanvas
{
    [Header("Buttons")]
    public Button nextLevelButton;
    public Button resetButton;
    public Button backToLevelSelectButton;

    [Header("📊 Thông tin Level")]
    public TextMeshProUGUI levelText;

    [Header("⭐ Sao hiện tại")]
    public GameObject[] currentStarImages; // 3 sao cho lần chơi vừa rồi

    [Header("📈 Điểm số hiện tại")]
    public TextMeshProUGUI currentScoreText;

    [Header("🏆 Kỷ lục")]
    public TextMeshProUGUI recordScoreText;
    public GameObject[] recordStarImages; // 3 sao cho kỷ lục

    public override void Setup()
    {
        base.Setup();
        
        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.RemoveAllListeners();
            nextLevelButton.onClick.AddListener(OnNextLevelButtonClicked);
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
    }

    public override void Open()
    {
        base.Open();
        UpdateWinInfo();
        AnimateStars();
    }

    private void UpdateWinInfo()
    {
        int currentLevel = LevelManager.Instance.GetCurrentLevelIndex();
        string levelName = LevelManager.Instance.GetLevelName(currentLevel);

        // Tên level
        if (levelText != null)
        {
            if (!string.IsNullOrEmpty(levelName))
            {
                levelText.text = $"Level{currentLevel + 1}Completed!";
            }
            else
            {
                levelText.text = $"Level{currentLevel + 1}Completed!";
            }
        }

        if (GameManager.Instance != null)
        {
            int currentScore = GameManager.Instance.GetCurrentScore();
            int maxScore = GameManager.Instance.GetMaxScore();
            int currentStars = GameManager.Instance.GetStarCount();
            
            int record = GameManager.Instance.GetLevelRecord(currentLevel);
            int recordStars = GameManager.Instance.GetLevelStars(currentLevel);

            // ✅ SAO HIỆN TẠI (vừa chơi)
            UpdateStars(currentStarImages, currentStars);

            // ✅ ĐIỂM HIỆN TẠI
            if (currentScoreText != null)
            {
                currentScoreText.text = $"{currentScore}";
            }

            // ✅ KỶ LỤC
            if (recordScoreText != null)
            {
                recordScoreText.text = $"{record}";
            }

            // ✅ SAO KỶ LỤC
            UpdateStars(recordStarImages, recordStars);
        }

        // Kiểm tra có level tiếp theo không
        int nextLevel = LevelManager.Instance.GetCurrentLevelIndex() + 1;
        bool hasNextLevel = nextLevel < LevelManager.Instance.GetTotalLevels();

        if (nextLevelButton != null)
        {
            nextLevelButton.gameObject.SetActive(hasNextLevel);
        }
    }

    // ✅ CẬP NHẬT SAO
    private void UpdateStars(GameObject[] starArray, int starCount)
    {
        if (starArray == null || starArray.Length != 3) return;

        for (int i = 0; i < 3; i++)
        {
            if (starArray[i] != null)
            {
                starArray[i].SetActive(i < starCount);
            }
        }
    }

    // ✅ ANIMATION CHO SAO
    private void AnimateStars()
    {
        if (currentStarImages == null) return;

        foreach (GameObject star in currentStarImages)
        {
            if (star != null && star.activeSelf)
            {
                star.transform.localScale = Vector3.zero;
            }
        }

        // Animate từng sao với delay
        for (int i = 0; i < currentStarImages.Length; i++)
        {
            if (currentStarImages[i] != null && currentStarImages[i].activeSelf)
            {
                int index = i;
                DOVirtual.DelayedCall(0.3f + (index * 0.2f), () =>
                {
                    currentStarImages[index].transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
                });
            }
        }
    }

    private void OnNextLevelButtonClicked()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }

        UIManager.Instance.EnableWin(false);
        LevelManager.Instance.LoadNextLevel();
    }

    private void OnResetButtonClicked()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }

        UIManager.Instance.EnableWin(false);
        LevelManager.Instance.ReloadCurrentLevel();
    }

    private void OnBackToLevelSelectClicked()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }

        UIManager.Instance.EnableWin(false);
        LevelManager.Instance.BackToLevelSelect();
    }
}