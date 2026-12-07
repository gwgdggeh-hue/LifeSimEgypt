using UnityEngine;

public class JobSystem : MonoBehaviour
{
    // دالة عشان اللاعب يشتغل شغل بسيط (زي توصيل طلبات أو عامل)
    public void WorkPartTime()
    {
        if (GameManager.Instance == null) return;

        int age = GameManager.Instance.age;

        // التحقق من السن (مثلاً لازم يكون عنده 15 سنة عشان يشتغل)
        if (age < 15)
        {
            Debug.Log("لسه صغير على الشغل! ارجع كمل دراستك الأول.");
            return;
        }

        // لو السن مناسب، بياخد فلوس
        int earnedMoney = Random.Range(50, 150); // فلوس عشوائية كل شغلانة
        GameManager.Instance.money += earnedMoney;
        
        Debug.Log("اشتغلت شغلانة بسيطة وكسبت: " + earnedMoney + " جنيه.");
        Debug.Log("رصيدك الحالي: " + GameManager.Instance.money + " جنيه.");
    }

    // دالة عشان اللاعب يشتري عربية
    public void BuyCar(int carPrice)
    {
        if (GameManager.Instance == null) return;

        if (GameManager.Instance.money >= carPrice)
        {
            GameManager.Instance.money -= carPrice;
            Debug.Log("مبروك! إنت اشتريت عربية بـ " + carPrice + " جنيه.");
            // هنا بعدين هنضيف كود يخلي العربية تظهر في الخريطة
        }
        else
        {
            Debug.Log("معكش فلوس كفاية يا صاحبي! محتاج " + carPrice + " جنيه.");
        }
    }

    // دالة عشان اللاعب يدفع مصاريف (أكل، مواصلات، إلخ)
    public void PayExpenses(int amount)
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.money -= amount;
        
        if (GameManager.Instance.money < 0)
        {
            Debug.Log("أنت مفلس! لازم تشتغل عشان تسدد.");
            GameManager.Instance.money = 0; // مينفعش الرصيد يبقى بالسالب
        }
        else
        {
            Debug.Log("دفعت مصاريف: " + amount + " جنيه. الباقي: " + GameManager.Instance.money);
        }
    }
}
