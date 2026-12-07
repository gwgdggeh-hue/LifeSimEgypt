using UnityEngine;

public class DrivingSystem : MonoBehaviour
{
    public bool hasLicense = false;

    // دالة عشان اللاعب يطلع رخصة سواقة
    public void GetDrivingLicense()
    {
        if (GameManager.Instance == null) return;

        // لازم يكون عنده 18 سنة عشان يطلع رخصة
        if (GameManager.Instance.age < 18)
        {
            Debug.Log("لسه صغير على الرخصة! استنى لما توصل 18 سنة.");
            return;
        }

        // لازم يكون معاه فلوس للرخصة
        int licenseCost = 500;
        if (GameManager.Instance.money >= licenseCost)
        {
            GameManager.Instance.money -= licenseCost;
            hasLicense = true;
            Debug.Log("مبروك! طلعت رخصة سواقة. رصيدك: " + GameManager.Instance.money);
        }
        else
        {
            Debug.Log("معكش فلوس كفاية للرخصة. محتاج " + licenseCost + " جنيه.");
        }
    }

    // دالة عشان يسوق عربية (لو معاه رخصة)
    public void DriveCar()
    {
        if (!hasLicense)
        {
            Debug.Log("ممنوع تسوق من غير رخصة!");
            return;
        }

        Debug.Log("إنت بتسوق العربية دلوقتي... متسرعش!");
        // هنا بعدين هنضيف التحكم في العربية على الخريطة
    }
}
