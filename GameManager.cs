using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // بيانات اللاعب الأساسية
    public string playerName = "Player";
    public bool isMale = true;
    public int age = 10;
    public int money = 500; // رصيد مبدئي
    public string currentCity = "Cairo";

    void Awake()
    {
        // التأكد من وجود نسخة واحدة فقط من الـ GameManager
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Debug.Log("اللعبة بدأت.. أهلاً بك يا " + playerName);
        Debug.Log("السن الحالي: " + age + " سنة");
        LoadMap(currentCity);
    }

    // دالة تحميل الخريطة (هنطورها بعدين لما نركب Mapbox)
    void LoadMap(string city)
    {
        Debug.Log("جاري تحميل خريطة: " + city);
    }
}
