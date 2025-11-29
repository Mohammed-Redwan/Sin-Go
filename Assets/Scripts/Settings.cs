using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    public static bool mute = false;
    public Toggle soundToggle;
    public Sprite soundOn;
    public Sprite soundOff;

    void Awake()
    {
        // مزامنة Toggle مع mute عند البداية بدون إطلاق الحدث
        soundToggle.SetIsOnWithoutNotify(!mute);
        UpdateSoundEffect();
    }

    // هذه الدالة تبقى مربوطة بالـ Inspector
    public void ChangeToggle()
    {
        // نقلب قيمة mute
        mute = !mute;

        // حدث الصوت والصورة حسب الحالة الجديدة
        UpdateSoundEffect();
    }

    void UpdateSoundEffect()
    {
        // تغيير صورة Toggle والصوت
        Image toggleImage = soundToggle.transform.GetChild(0).GetComponent<Image>();
        toggleImage.sprite = mute ? soundOff : soundOn;
        AudioListener.volume = mute ? 0f : 1f;

        // تحديث Toggle بدون إشعار (لا نريد إطلاق الحدث مرة ثانية)
        soundToggle.SetIsOnWithoutNotify(!mute);
    }
}
