using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Results : SaveData
{
    public GameObject star1;
    public GameObject star2;
    public GameObject star3;
    public SceneController sceneCon;

    protected override void Start()
    {
        base.Start();
        showScore();
    }

    public void NextDay()
    {
        if (current_last_day == 1) SceneManager.LoadScene("Day2");
        else if (current_last_day == 2) SceneManager.LoadScene("Day3");
        else if (current_last_day == 3) SceneManager.LoadScene("Day4");
        else if (current_last_day == 4) SceneManager.LoadScene("Day5");
        else if (current_last_day == 5) SceneManager.LoadScene("Endless");
        else SceneManager.LoadScene("TestScene");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("TitleMainMenu");
    }

    public void showScore()
    {
        GameObject[] obj = { star1, star2, star3 };
        foreach (GameObject bg in obj)
        {
            bg.SetActive(false);
        }
        if (current_last_day == 1) SetActiveStars(current_day1_score);
        else if (current_last_day == 2) SetActiveStars(current_day2_score);
        else if (current_last_day == 3) SetActiveStars(current_day3_score);
        else if (current_last_day == 4) SetActiveStars(current_day4_score);
        else if (current_last_day == 5) SetActiveStars(current_day5_score);
        else SetActiveStars(0);
    }

    void SetActiveStars(int number)
    {
        if (number == 1)
        {
            star1.SetActive(true);
        }
        if (number == 2)
        {
            star1.SetActive(true);
            star2.SetActive(true);
        }
        if (number == 3)
        {
            star1.SetActive(true);
            star2.SetActive(true);
            star3.SetActive(true);
        }
    }
}
