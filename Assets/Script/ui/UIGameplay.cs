using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIGameplay : UICanvas
{
    [Header("Buttons")]
    public Button pauseButton;
    public Button resetButton;

    [Header("Mobile Controls")]
    public Button upButton;
    public Button downButton;
    public Button leftButton;
    public Button rightButton;

    [Header("Seed Indicator")]
    public Image seedIndicator;
    public Sprite seedEmptySprite;
    public Sprite seedFullSprite;

    [Header("Level Info (Tùy chọn)")]
    public TextMeshProUGUI levelNameText;

    private PlayerGridController player;

    public override void Setup()
    {
        base.Setup();
        
        if (pauseButton != null)
        {
            pauseButton.onClick.RemoveAllListeners();
            pauseButton.onClick.AddListener(OnPauseButtonClicked);
        }

        if (resetButton != null)
        {
            resetButton.onClick.RemoveAllListeners();
            resetButton.onClick.AddListener(OnResetButtonClicked);
        }

        // Setup mobile controls
        if (upButton != null)
        {
            upButton.onClick.RemoveAllListeners();
            upButton.onClick.AddListener(() => OnDirectionButtonClicked(Vector2Int.up));
        }

        if (downButton != null)
        {
            downButton.onClick.RemoveAllListeners();
            downButton.onClick.AddListener(() => OnDirectionButtonClicked(Vector2Int.down));
        }

        if (leftButton != null)
        {
            leftButton.onClick.RemoveAllListeners();
            leftButton.onClick.AddListener(() => OnDirectionButtonClicked(Vector2Int.left));
        }

        if (rightButton != null)
        {
            rightButton.onClick.RemoveAllListeners();
            rightButton.onClick.AddListener(() => OnDirectionButtonClicked(Vector2Int.right));
        }
    }

    public override void Open()
    {
        base.Open();
        UpdateLevelInfo();
        FindPlayer();
        UpdateSeedIndicator();
    }

    private void Update()
    {
        // Cập nhật trạng thái mầm cây mỗi frame
        if (player != null)
        {
            UpdateSeedIndicator();
        }
    }

    private void FindPlayer()
    {
        player = FindObjectOfType<PlayerGridController>();
        if (player == null)
        {
            Debug.LogWarning("UIGameplay: Không tìm thấy Player!");
        }
    }

    private void UpdateLevelInfo()
    {
        if (levelNameText != null)
        {
            int currentLevel = LevelManager.Instance.GetCurrentLevelIndex();
            string levelName = LevelManager.Instance.GetLevelName(currentLevel);
            
            if (!string.IsNullOrEmpty(levelName))
            {
                levelNameText.text = $"Level {currentLevel + 1}: {levelName}";
            }
            else
            {
                levelNameText.text = $"Level {currentLevel + 1}";
            }
        }
    }

    private void UpdateSeedIndicator()
    {
        if (seedIndicator == null) return;
        if (player == null) return;

        // Cập nhật sprite dựa trên trạng thái mầm
        if (player.hasSeed)
        {
            if (seedFullSprite != null)
                seedIndicator.sprite = seedFullSprite;
        }
        else
        {
            if (seedEmptySprite != null)
                seedIndicator.sprite = seedEmptySprite;
        }
    }

    private void OnDirectionButtonClicked(Vector2Int direction)
    {
        if (SoundManager.Instance != null)
        {
           
        }

        if (player != null)
        {
            player.TryMoveFromUI(direction);
        }
    }

    private void OnPauseButtonClicked()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }

       
        UIManager.Instance.EnablePasue(true);
    }

    private void OnResetButtonClicked()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }

        LevelManager.Instance.ReloadCurrentLevel();
    }
}