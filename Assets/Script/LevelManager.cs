using UnityEngine;
using DG.Tweening;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Database chứa tất cả Level")]
    public LevelDatabase levelDatabase;

    [Header("Trạng thái Game")]
    private int currentLevelIndex = 0;
    private GameObject currentLevelInstance;

    void Awake()
    {
        if (Instance == null) 
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else 
        {
            Destroy(gameObject);
            return;
        }

        LoadProgress();
    }

    public void LoadLevel(int levelIndex)
    {
        if (levelDatabase == null || levelIndex < 0 || levelIndex >= levelDatabase.allLevels.Count)
        {
            Debug.LogError($"Level {levelIndex} không tồn tại!");
            return;
        }

        // Xoá level cũ
        if (currentLevelInstance != null)
        {
            Destroy(currentLevelInstance);
        }

        currentLevelIndex = levelIndex;
        var levelInfo = levelDatabase.allLevels[levelIndex];

        if (levelInfo.levelPrefab == null)
        {
            Debug.LogError($"Level {levelIndex} chưa có prefab!");
            return;
        }

        // Spawn level mới
        currentLevelInstance = Instantiate(levelInfo.levelPrefab);
        currentLevelInstance.name = $"Level_{levelIndex + 1}";
        currentLevelInstance.SetActive(true);

        // ✅ FIX: Đợi 0.1s để Unity dọn dẹp xong level cũ rồi mới tính điểm
        // Nếu không đợi, hàm FindObjectsOfType sẽ tìm thấy cả mầm cây của level cũ
        DOVirtual.DelayedCall(0.1f, () => 
        {
            // KHỞI TẠO ĐIỂM CHO LEVEL MỚI SAU KHI LEVEL CŨ ĐÃ BIẾN MẤT HOÀN TOÀN
            if (GameManager.Instance != null)
            {
                GameManager.Instance.InitializeLevel(levelIndex);
            }

            Debug.Log($"✅ Đã load Level {levelIndex + 1}: {levelInfo.levelName}");

            // Hiển thị UI Gameplay
            UIManager.Instance.EnableLevelPanel(false);
            UIManager.Instance.EnableGameplay(true);
        });
    }

    public void ReloadCurrentLevel()
    {
        LoadLevel(currentLevelIndex);
    }

    public void LoadNextLevel()
    {
        int nextIndex = currentLevelIndex + 1;
        
        if (nextIndex >= levelDatabase.allLevels.Count)
        {
            Debug.Log("🎉 Đã hoàn thành tất cả level!");
            BackToLevelSelect();
            return;
        }

        UnlockLevel(nextIndex);
        LoadLevel(nextIndex);
    }

    public void BackToLevelSelect()
    {
        // Xoá level hiện tại
        if (currentLevelInstance != null)
        {
            Destroy(currentLevelInstance);
            currentLevelInstance = null;
        }

        // TẮT TẤT CẢ UI
        UIManager.Instance.EnableGameplay(false);
        UIManager.Instance.EnableWin(false);
        UIManager.Instance.EnablePasue(false);
        
        // BẬT UI CHỌN LEVEL
        UIManager.Instance.EnableLevelPanel(true);
        
        // Refresh level buttons
        DOVirtual.DelayedCall(0.1f, () => 
        {
            UIChooseLevel uiLevel = UIManager.Instance.GetUI<UIChooseLevel>();
            if (uiLevel != null)
            {
                uiLevel.RefreshLevelButtons();
            }
        });
    }

    public void UnlockLevel(int levelIndex)
    {
        if (levelDatabase == null || levelIndex < 0 || levelIndex >= levelDatabase.allLevels.Count) return;

        string key = $"Level_{levelIndex}_Unlocked";
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
    }

    public void MarkLevelCompleted(int levelIndex)
    {
        if (levelDatabase == null || levelIndex < 0 || levelIndex >= levelDatabase.allLevels.Count) return;

        string key = $"Level_{levelIndex}_Completed";
        PlayerPrefs.SetInt(key, 1);
        
        UnlockLevel(levelIndex + 1);
        
        PlayerPrefs.Save();
        Debug.Log($"✅ Level {levelIndex + 1} đã hoàn thành!");
    }

    public bool IsLevelUnlocked(int levelIndex)
    {
        if (levelDatabase == null || levelIndex < 0 || levelIndex >= levelDatabase.allLevels.Count) return false;
        if (levelIndex == 0) return true;

        string key = $"Level_{levelIndex}_Unlocked";
        return PlayerPrefs.GetInt(key, 0) == 1;
    }

    public bool IsLevelCompleted(int levelIndex)
    {
        if (levelDatabase == null || levelIndex < 0 || levelIndex >= levelDatabase.allLevels.Count) return false;

        string key = $"Level_{levelIndex}_Completed";
        return PlayerPrefs.GetInt(key, 0) == 1;
    }

    public void ResetAllProgress()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("🔄 Đã reset toàn bộ tiến trình!");
        
        UIChooseLevel uiLevel = UIManager.Instance.GetUI<UIChooseLevel>();
        if (uiLevel != null && UIManager.Instance.IsUIOpened<UIChooseLevel>())
        {
            uiLevel.RefreshLevelButtons();
        }
    }

    private void LoadProgress()
    {
        UnlockLevel(0);
    }

    public int GetCurrentLevelIndex()
    {
        return currentLevelIndex;
    }

    public int GetTotalLevels()
    {
        if (levelDatabase == null) return 0;
        return levelDatabase.allLevels.Count;
    }

    public string GetLevelName(int index)
    {
        if (levelDatabase == null || index < 0 || index >= levelDatabase.allLevels.Count) return "";
        return levelDatabase.allLevels[index].levelName;
    }

    public Sprite GetLevelThumbnail(int index)
    {
        if (levelDatabase == null || index < 0 || index >= levelDatabase.allLevels.Count) return null;
        return levelDatabase.allLevels[index].thumbnail;
    }
}