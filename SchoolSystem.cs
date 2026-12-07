using UnityEngine;

public class SchoolSystem : MonoBehaviour
{
    // دالة عشان اللاعب يروح المدرسة
    public void GoToSchool()
    {
        if (GameManager.Instance == null) return;

        int age = GameManager.Instance.age;

        // التحقق من السن (المدرسة من 10 لـ 18 سنة)
        if (age < 10 || age > 18)
        {
            Debug.Log("مش وقت المدرسة دلوقتي!");
            return;
        }

        // زيادة مستوى التعليم
        GameManager.Instance.educationLevel++;
        
        Debug.Log("روحت المدرسة النهاردة. مستوى تعليمك بقى: " + GameManager.Instance.educationLevel);
        
        // المدرسة بتاخد وقت ومجهود، ممكن نضيف تأثير على الفلوس أو الصحة بعدين
        GameManager.Instance.money -= 10; // مصاريف مواصلات ومقصف
        Debug.Log("دفعت 10 جنيه مصاريف المدرسة. رصيدك: " + GameManager.Instance.money);
    }

    // دالة عشان اللاعب يذاكر في البيت
    public void StudyAtHome()
    {
        if (GameManager.Instance == null) return;

        // المذاكرة بتزود التعليم بس أقل من المدرسة
        GameManager.Instance.educationLevel++;
        Debug.Log("ذاكرت في البيت. مستوى تعليمك بقى: " + GameManager.Instance.educationLevel);
    }

    // دالة عشان اللاعب يقدم امتحان (لو مستواه عالي)
    public void TakeExam()
    {
        if (GameManager.Instance == null) return;

        if (GameManager.Instance.educationLevel >= 50) // مثلاً محتاج 50 نقطة تعليم
        {
            Debug.Log("مبروك! إنت نجحت في الامتحان ودخلت كلية!");
            // هنا ممكن نفتح مسارات شغل جديدة زي (طبيب، مهندس)
        }
        else
        {
            Debug.Log("مستواك التعليمي ضعيف. ذاكر أكتر قبل الامتحان!");
        }
    }
}
