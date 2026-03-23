using UnityEngine;

[System.Serializable]
public class PlayerData
{
    public int currentLevel;
    public float timePlayed;
    public int currentScore;

    // Constructor để tạo dữ liệu mặc định
    public PlayerData()
    {
        currentLevel = 1;
        timePlayed = 0f;
        currentScore = 0;
    }
}