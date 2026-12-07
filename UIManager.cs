using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("شاشة البداية (Main Menu)")]
    public GameObject mainMenuPanel;
    public Button startGameButton;

    [Header("شاشة اللعب (Game UI)")]
    public GameObject gameHUDPanel;
    public TextMeshProUGUI ageText;
    public TextMeshProUGUI moneyText;

    void Start()
    {
        // ربط زرار البداية
        if (startGameButton != null)
        {
            startGameButton.onClick.AddListener(StartGame);
        }

        // إظهار شاشة البداية وإخفاء شاشة اللعب في الأول
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (gameHUDPanel != null) gameHUDPanel.SetActive(false);
    }

    void Update()
    {
        // تحديث البيانات اللي بتظهر على الشاشة (السن والفلوس) كل فريم
        if (GameManager.Instance != null && gameHUDPanel != null && gameHUDPanel.activeSelf)
        {
            if (ageText != null) ageText.text = "العمر: " + GameManager.Instance.age + " سنة";
            if (moneyText != null) moneyText.text = "الفلوس: " + GameManager.Instance.money + " جنيه";
        }
    }

    void StartGame()
    {
        // إخفاء شاشة البداية وإظهار شاشة اللعب
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (gameHUDPanel != null) gameHUDPanel.SetActive(true);

        Debug.Log("اللعبة بدأت! أهلاً بيك.");
    }
}
