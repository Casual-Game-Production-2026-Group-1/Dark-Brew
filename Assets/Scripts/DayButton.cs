using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DayButton : MonoBehaviour
{
    public SaveData save_data;
    public int day_number;
    public TextMeshProUGUI button_text;
    public TextMeshProUGUI score_text;
    public bool interactable = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (day_number == 1) score_text.text = "HS: " + save_data.current_day1_score;
        if (day_number == 2)
        {
            score_text.text = "HS: " + save_data.current_day2_score;
            if (save_data.current_day1_score <= 0) Disable();
        }
        if (day_number == 3)
        {
            score_text.text = "HS: " + save_data.current_day3_score;
            if (save_data.current_day2_score <= 0) Disable();
        }
        if (day_number == 4)
        {
            score_text.text = "HS: " + save_data.current_day4_score;
            if (save_data.current_day3_score <= 0) Disable();
        }
        if (day_number == 5)
        {
            score_text.text = "HS: " + save_data.current_day5_score;
            if (save_data.current_day4_score <= 0) Disable();
        }
        if (day_number == 6)
        {
            score_text.text = "HS: " + save_data.current_highest_endless;
            if (save_data.current_day5_score <= 0) Disable();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    void Disable()
    {
        interactable = false;
        button_text.alpha = 0.3f;
        button_text.text = "<s>" + button_text.text;
    }
}
