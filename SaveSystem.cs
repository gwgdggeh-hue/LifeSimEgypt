using UnityEngine;
using System.IO;

public class SaveSystem : MonoBehaviour
{
    private string saveFilePath;

    void Start()
    {
        // تحديد مسار حفظ الملف على الجهاز
        saveFilePath = Application.persistentDataPath + "/lifesim_save.json";
    }

    // دالة الحفظ
    public void SaveGame()
    {
        if (GameManager.Instance == null) return;

        // تجهيز البيانات للحفظ
        PlayerSaveData data = new PlayerSaveData
        {
            playerName = GameManager.Instance.playerName,
            isMale = GameManager.Instance.isMale,
            age = GameManager.Instance.age,
            money = GameManager.Instance.money,
            educationLevel = GameManager.Instance.educationLevel
        };

        // تحويل البيانات لنص وحفظها
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFilePath, json);
        
        Debug.Log("تم حفظ اللعبة بنجاح في: " + saveFilePath);
    }

    // دالة التحميل
    public void LoadGame()
    {
        if (File.Exists(saveFilePath))
        {
            string json = File.ReadAllText(saveFilePath);
            PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);

            // رجع البيانات للعبة
            GameManager.Instance.playerName = data.playerName;
            GameManager.Instance.isMale = data.isMale;
            GameManager.Instance.age = data.age;
            GameManager.Instance.money = data.money;
            GameManager.Instance.educationLevel = data.educationLevel;

            Debug.Log("تم تحميل اللعبة بنجاح!");
        }
        else
        {
            Debug.Log("مفيش ملف حفظ قديم.");
        }
    }
}

// كلاس عشان نخزن فيه البيانات اللي هتتحفظ
[System.Serializable]
public class PlayerSaveData
{
    public string playerName;
    public bool isMale;
    public int age;
    public int money;
    public int educationLevel;
}
