using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerSetup : MonoBehaviour
{
    public TMP_InputField nameInput;
    public Toggle maleToggle;
    public Toggle femaleToggle;
    public Button startButton;

    void Start()
    {
        // ربط زرار البداية بالدالة
        startButton.onClick.AddListener(OnStartClicked);
    }

    void OnStartClicked()
    {
        // التأكد إن اللاعب كتب اسمه
        if (string.IsNullOrEmpty(nameInput.text))
        {
            Debug.Log("لازم تكتب اسمك الأول!");
            return;
        }

        // حفظ البيانات في الـ GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.playerName = nameInput.text;
            GameManager.Instance.isMale = maleToggle.isOn;
            
            Debug.Log("أهلاً بك يا " + GameManager.Instance.playerName);
            Debug.Log("الجنس: " + (GameManager.Instance.isMale ? "ولد" : "بنت"));
            
            // هنا ممكن ننقل اللاعب للمشهد التالي (الخريطة)
            // SceneManager.LoadScene("MainGame");
        }
    }
}
