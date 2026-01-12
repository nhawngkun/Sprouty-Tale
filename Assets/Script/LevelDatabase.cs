using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "LevelDatabase", menuName = "Game/Level Database")]
public class LevelDatabase : ScriptableObject
{
    [System.Serializable]
    public class LevelInfo
    {
        public string levelName;
        public GameObject levelPrefab;
        public Sprite thumbnail;
    }

    [Header("Tất cả Level trong Game")]
    public List<LevelInfo> allLevels = new List<LevelInfo>();
}