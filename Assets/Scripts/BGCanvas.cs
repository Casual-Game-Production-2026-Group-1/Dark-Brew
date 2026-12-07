using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BGCanvas : MonoBehaviour
{
    public Image morning_bg;
    public Image afternoon_bg;
    public Image night_bg;
    public Image outside_morning_bg;
    public Image outside_afternoon_bg;
    public Image outside_night_bg;
    public Image back_bg;

    void Start()
    {
        Morning();
        Front();
    }
    public void Morning()
    {
        morning_bg.CrossFadeAlpha(255.0f, 4.0f, false);
        outside_morning_bg.CrossFadeAlpha(255.0f, 5.0f, false);
        afternoon_bg.CrossFadeAlpha(0.0f, 5.0f, false);
        outside_afternoon_bg.CrossFadeAlpha(0.0f, 5.0f, false);
        night_bg.CrossFadeAlpha(0.0f, 5.0f, false);
        outside_night_bg.CrossFadeAlpha(0.0f, 5.0f, false);
    }
    public void Afternoon()
    {
        morning_bg.CrossFadeAlpha(0.0f, 4.0f, false);
        outside_morning_bg.CrossFadeAlpha(0.0f, 5.0f, false);
        afternoon_bg.CrossFadeAlpha(255.0f, 5.0f, false);
        outside_afternoon_bg.CrossFadeAlpha(255.0f, 5.0f, false);
        night_bg.CrossFadeAlpha(0.0f, 5.0f, false);
        outside_night_bg.CrossFadeAlpha(0.0f, 5.0f, false);
    }
    public void Night()
    {
        morning_bg.CrossFadeAlpha(0.0f, 4.0f, false);
        outside_morning_bg.CrossFadeAlpha(0.0f, 5.0f, false);
        afternoon_bg.CrossFadeAlpha(0.0f, 5.0f, false);
        outside_afternoon_bg.CrossFadeAlpha(0.0f, 5.0f, false);
        night_bg.CrossFadeAlpha(255.0f, 5.0f, false);
        outside_night_bg.CrossFadeAlpha(255.0f, 5.0f, false);
    }
    public void Back()
    {
        back_bg.CrossFadeAlpha(255.0f, 0.0f, false);
    }
    public void Front()
    {
        back_bg.CrossFadeAlpha(0.0f, 0.0f, false);
    }
}
