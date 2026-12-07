using UnityEngine;
using System;

public class AgeSystem : MonoBehaviour
{
    // الوقت اللي بيعدي بين كل سنة وسنة في اللعبة (بالثواني الحقيقية)
    // مثلاً 60 ثانية = سنة في اللعبة (تقدر تغيرها)
    public float timeForOneYear = 60f; 
    
    private float timer = 0f;

    void Update()
    {
        // بنزود العداد
        timer += Time.deltaTime;

        // لو العداد وصل للوقت المحدد، نزود سنة للاعب
        if (timer >= timeForOneYear)
        {
            AdvanceYear();
            timer = 0f; // بنصفر العداد عشان نبدأ السنة الجديدة
        }
    }

    void AdvanceYear()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.age++; // اللاعب بيكبر سنة
            
            Debug.Log("عيد ميلاد سعيد! السن الحالي: " + GameManager.Instance.age + " سنة");

            // هنا هنضيف المنطق بتاع المراحل (المستويات)
            CheckLevelMilestones();
        }
    }

    void CheckLevelMilestones()
    {
        int currentAge = GameManager.Instance.age;

        // تحديد المصير بناءً على العمر
        if (currentAge == 15)
        {
            Debug.Log("انتقلت للمرحلة الثانية: سن المراهقة. دلوقتي تقدر تتعلم سواقة!");
        }
        else if (currentAge == 18)
        {
            Debug.Log("انتقلت للمرحلة الثالثة: سن الرشد. تقدر تشتغل شغل رسمي وتطلع رخصة!");
        }
        else if (currentAge == 21)
        {
            Debug.Log("انتقلت للمرحلة الرابعة: تقدر تختار تخصصك الجامعي!");
        }
        // ممكن نضيف مراحل تانية زي الزواج والشيخوخة
    }
}
