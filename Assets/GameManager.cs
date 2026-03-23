using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Lab 1: Static Variable (Singleton Pattern)
    public static GameManager Instance { get; private set; }

    public GameConfig config; // Tham chiếu đến Lab 5
    public PlayerData currentData;

    private void Awake()
    {
        // Lab 2: DontDestroyOnLoad & Kiểm tra Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Giữ object này khi qua Scene
        }
        else
        {
            Destroy(gameObject); // Hủy nếu bị nhân bản
        }
    }

    private void Start()
    {
        // Tải dữ liệu khi game vừa bật
        currentData = SaveSystem.LoadGame();
    }

    // Các hàm gọi khi tương tác UI
    public void SaveCurrentProgress()
    {
        SaveSystem.SaveGame(currentData);
        CheckAndSaveHighScore(currentData.currentScore);
    }

    // Lab 3: Dùng PlayerPrefs lưu Kỷ lục (HighScore)
    private void CheckAndSaveHighScore(int score)
    {
        int currentHighScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > currentHighScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save(); // Bắt buộc gọi Save()
            Debug.Log("Kỷ lục mới: " + score);
        }
    }

    // Chuyển Scene ví dụ
    public void LoadGameScene()
    {
        SceneManager.LoadScene("GameScene");
    }
}