using UnityEngine;
using System.IO;

public static class SaveSystem
{
    // Cố định đường dẫn lưu file an toàn trên mọi hệ điều hành
    private static string savePath = Application.persistentDataPath + "/playerSave.json";

    public static void SaveGame(PlayerData data)
    {
        // Chuyển Object thành chuỗi JSON (Lab 4)
        string json = JsonUtility.ToJson(data, true); // true để format JSON cho dễ đọc

        // Ghi chuỗi JSON ra File (Lab 6)
        File.WriteAllText(savePath, json);
        Debug.Log("Đã lưu game tại: " + savePath);
    }

    public static PlayerData LoadGame()
    {
        if (File.Exists(savePath))
        {
            // Đọc file từ ổ cứng (Lab 6)
            string json = File.ReadAllText(savePath);

            // Chuyển chuỗi JSON ngược lại thành Object (Lab 4)
            PlayerData loadedData = JsonUtility.FromJson<PlayerData>(json);
            Debug.Log("Đã tải game thành công!");
            return loadedData;
        }
        else
        {
            Debug.LogWarning("Không tìm thấy file save. Tạo dữ liệu mới.");
            return new PlayerData(); // Trả về dữ liệu mới tinh
        }
    }
}