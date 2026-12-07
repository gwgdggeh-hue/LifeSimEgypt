using UnityEngine;
// ملحوظة: السطرين دول بتوع Mapbox، هنفعلهم بعدين لما نركب الباكدج
// using Mapbox.Unity.Map;
// using Mapbox.Utils;

public class MapController : MonoBehaviour
{
    // هنا هنحط الإحداثيات (خط الطول والعرض) بتاعة القاهرة
    // القاهرة: 30.0444° N, 31.2357° E
    public float latitude = 30.0444f;
    public float longitude = 31.2357f;

    void Start()
    {
        // هنادي على دالة تحميل الخريطة أول ما اللعبة تبدأ
        LoadCityOnMap(GameManager.Instance.currentCity);
    }

    public void LoadCityOnMap(string cityName)
    {
        Debug.Log("جاري تجهيز الخريطة لمدينة: " + cityName);

        // هنا هنحول اسم المدينة لإحداثيات (هنتعلمها بعدين مع Mapbox)
        if (cityName == "Cairo" || cityName == "القاهرة")
        {
            latitude = 30.0444f;
            longitude = 31.2357f;
        }
        else if (cityName == "Alexandria" || cityName == "الإسكندرية")
        {
            latitude = 31.2001f;
            longitude = 29.9187f;
        }

        Debug.Log("تم تحديد الموقع: خط العرض " + latitude + "، خط الطول " + longitude);
        
        // الكود ده هيتفعل لما نركب Mapbox
        // UpdateMapPosition();
    }

    /* 
    // الدالة دي هنستخدمها لما نركب Mapbox SDK
    void UpdateMapPosition()
    {
        var map = GetComponent<AbstractMap>();
        if (map != null)
        {
            map.Initialize(new Vector2d(latitude, longitude), 15);
        }
    }
    */
}
