using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("⚙️ Cấu hình điểm")]
    public int pointsPerSprout = 100;
    public int pointsPerEnemy = 100;

    // ============ SCORE MANAGEMENT ============
    private int currentScore = 0;
    private int maxPossibleScore = 0;
    private int currentLevelIndex = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ============================================
    // GAME WIN/LOSE
    // ============================================

    public void TriggerWin()
    {
        Debug.Log("🎉 WIN GAME! Bạn đã trồng hoa thành công!");

        int currentLevel = LevelManager.Instance.GetCurrentLevelIndex();
        LevelManager.Instance.MarkLevelCompleted(currentLevel);

        // ✅ LƯU KỶ LỤC VÀ SỐ SAO
        SaveLevelRecord();

        UIManager.Instance.EnableGameplay(false);
        UIManager.Instance.EnableWin(true);
        UIManager.Instance.EnablePasue(false);

        if (SoundManager.Instance != null)
        {
             SoundManager.Instance.PlayVFXSound(0);
        }
    }

    public void TriggerLose()
    {
        Debug.Log("💀 THUA! Player đã bị Enemy đánh bại.");

        // ✅ THÊM: Hiển thị UI Loss
        LevelManager.Instance.ReloadCurrentLevel();
    }

    // ============================================
    // SCORE SYSTEM
    // ============================================

    // Khởi tạo điểm cho level mới
    public void InitializeLevel(int levelIndex)
    {
        currentLevelIndex = levelIndex;
        currentScore = 0;

        // Quét và tính tổng điểm tối đa của level
        CalculateMaxScore();

        Debug.Log($"📊 Level {levelIndex + 1} - Max Score: {maxPossibleScore}");
    }

    // Quét tất cả object trong level để tính điểm tối đa
    private void CalculateMaxScore()
    {
        maxPossibleScore = 0;

        // Đếm SproutPiece
        SproutPiece[] sprouts = FindObjectsOfType<SproutPiece>();
        maxPossibleScore += sprouts.Length * pointsPerSprout;

        // Đếm Enemy (cả EnemyPiece và EnemyProPiece)
        EnemyPiece[] normalEnemies = FindObjectsOfType<EnemyPiece>();
        EnemyProPiece[] proEnemies = FindObjectsOfType<EnemyProPiece>();
        maxPossibleScore += (normalEnemies.Length + proEnemies.Length) * pointsPerEnemy;

        Debug.Log($"🌱 Sprouts: {sprouts.Length} x {pointsPerSprout} = {sprouts.Length * pointsPerSprout}");
        Debug.Log($"👾 Enemies: {normalEnemies.Length + proEnemies.Length} x {pointsPerEnemy} = {(normalEnemies.Length + proEnemies.Length) * pointsPerEnemy}");
    }

    // Thêm điểm khi player làm được việc gì đó
    public void AddScore(int points)
    {
        currentScore += points;
        Debug.Log($"✨ +{points} điểm! Tổng: {currentScore}/{maxPossibleScore}");
    }

    // Lấy điểm hiện tại
    public int GetCurrentScore()
    {
        return currentScore;
    }

    // Lấy điểm tối đa
    public int GetMaxScore()
    {
        return maxPossibleScore;
    }

    // Tính phần trăm điểm đạt được
    public float GetScorePercentage()
    {
        if (maxPossibleScore == 0) return 0f;
        return (float)currentScore / maxPossibleScore * 100f;
    }

    // ✅ FIX: Tính số sao dựa trên phần trăm điểm (XỬ LÝ TRƯỜNG HỢP 0/0)
    public int GetStarCount()
    {
        // ✅ TRƯỜNG HỢP ĐẶC BIỆT: Nếu maxScore = 0 (map không có sprout/enemy)
        // Thì chỉ cần hoàn thành là cho 3 sao
        if (maxPossibleScore == 0)
        {
            Debug.Log("⭐ Map không có điểm, tự động cho 3 sao khi hoàn thành");
            return 3;
        }

        float percentage = GetScorePercentage();

        if (percentage >= 100f) return 3; // Full điểm = 3 sao
        if (percentage >= 50f) return 2;  // Trên 50% = 2 sao
        if (percentage > 0f) return 1;    // Dưới 50% = 1 sao
        return 0;
    }

    // Lưu kỷ lục của level
    public void SaveLevelRecord()
    {
        int stars = GetStarCount();
        int currentRecord = GetLevelRecord(currentLevelIndex);
        int currentStars = GetLevelStars(currentLevelIndex);

        // Lưu điểm cao nhất
        if (currentScore > currentRecord)
        {
            string scoreKey = $"Level_{currentLevelIndex}_Record";
            PlayerPrefs.SetInt(scoreKey, currentScore);
            Debug.Log($"🏆 Kỷ lục mới! {currentScore} điểm");
        }

        // Lưu số sao cao nhất
        if (stars > currentStars)
        {
            string starKey = $"Level_{currentLevelIndex}_Stars";
            PlayerPrefs.SetInt(starKey, stars);
            Debug.Log($"⭐ Số sao mới! {stars} sao");
        }

        PlayerPrefs.Save();
    }

    // Lấy kỷ lục điểm của level
    public int GetLevelRecord(int levelIndex)
    {
        string key = $"Level_{levelIndex}_Record";
        return PlayerPrefs.GetInt(key, 0);
    }

    // Lấy số sao của level
    public int GetLevelStars(int levelIndex)
    {
        string key = $"Level_{levelIndex}_Stars";
        return PlayerPrefs.GetInt(key, 0);
    }

    // Reset điểm (dùng khi replay level)
    public void ResetScore()
    {
        currentScore = 0;
    }
}