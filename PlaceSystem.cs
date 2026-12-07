using UnityEngine;

public class PlaceSystem : MonoBehaviour
{
    // دالة عشان اللاعب يروح المسجد
    public void GoToMosque()
    {
        if (GameManager.Instance == null) return;

        Debug.Log("إنت دلوقتي في المسجد. جاري الصلاة...");
        
        // هنا ممكن نضيف تأثير على "الصحة النفسية" أو "الأخلاق" للاعب
        // مثلاً: GameManager.Instance.morale += 10;
        
        Debug.Log("خلصت الصلاة. ربنا يتقبل!");
    }

    // دالة عامة عشان اللاعب يروح أي مكان تاني (زي المستشفى أو النادي)
    public void EnterPlace(string placeName)
    {
        if (GameManager.Instance == null) return;

        Debug.Log("إنت دخلت: " + placeName);

        // لو المكان مستشفى، ممكن نعالج اللاعب
        if (placeName == "Hospital" || placeName == "مستشفى")
        {
            Debug.Log("اتعالجت. صحتك بقت كويسة!");
            // GameManager.Instance.health = 100;
        }
        // لو المكان مدرسة، ننادي على نظام المدرسة
        else if (placeName == "School" || placeName == "مدرسة")
        {
            SchoolSystem school = GetComponent<SchoolSystem>();
            if (school != null) school.GoToSchool();
        }
    }
}
