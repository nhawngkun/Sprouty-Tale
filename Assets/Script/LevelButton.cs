using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelButton : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI levelNumberText;
    public GameObject unlockImage;
    public GameObject lockImage;
    public GameObject completedCheckmark;
    public Button button;

    [Header("⭐ Hệ thống Sao")]
    public GameObject[] starImages; // 3 GameObject cho 3 sao

    private int levelIndex;

    public void Setup(int index)
    {
        levelIndex = index;

        if (levelNumberText != null)
        {
            levelNumberText.text = (index + 1).ToString();
        }

        bool isUnlocked = LevelManager.Instance.IsLevelUnlocked(index);
        bool isCompleted = LevelManager.Instance.IsLevelCompleted(index);

        if (unlockImage != null) unlockImage.SetActive(isUnlocked);
        if (lockImage != null) lockImage.SetActive(!isUnlocked);
        if (completedCheckmark != null) completedCheckmark.SetActive(isCompleted);

        // ✅ CẬP NHẬT SỐ SAO
        if (GameManager.Instance != null)
        {
            int stars = GameManager.Instance.GetLevelStars(index);
            UpdateStars(stars);
        }

        if (button != null)
        {
            button.interactable = isUnlocked;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnLevelButtonClicked);
        }

        Debug.Log($"Setup Level Button {index + 1}: Unlocked={isUnlocked}, Completed={isCompleted}");
    }

    private void UpdateStars(int starCount)
    {
        if (starImages == null || starImages.Length != 3) return;

        for (int i = 0; i < 3; i++)
        {
            if (starImages[i] != null)
            {
                starImages[i].SetActive(i < starCount);
            }
        }
    }

    private void OnLevelButtonClicked()
    {
        Debug.Log($"Đã chọn Level {levelIndex + 1}");

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }

        LevelManager.Instance.LoadLevel(levelIndex);
    }
}