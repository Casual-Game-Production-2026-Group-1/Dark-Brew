using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : SaveData
{
    public GameObject lepi_bg;
    public GameObject acro_bg;
    public GameObject ari_bg;
    public GameObject phobo_bg;
    public GameObject than_bg;
    protected override void Start()
    {
        base.Start();
        setBackground();
    }
    public void PlayAgain()
    {
        if (current_last_day == 1) SceneManager.LoadScene("Day1");
        else if (current_last_day == 2) SceneManager.LoadScene("Day2");
        else if (current_last_day == 3) SceneManager.LoadScene("Day3");
        else if (current_last_day == 4) SceneManager.LoadScene("Day4");
        else if (current_last_day == 5) SceneManager.LoadScene("Day5");
        else if (current_last_day == 6) SceneManager.LoadScene("Endless");
        else SceneManager.LoadScene("TestScene");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("TitleMainMenu");
    }

    public void setBackground()
    {
        GameObject[] obj = { lepi_bg, acro_bg, ari_bg, phobo_bg, than_bg };
        foreach (GameObject bg in obj)
        {
            bg.SetActive(false);
        }

        if (current_last_death == 0) lepi_bg.SetActive(true);
        if (current_last_death == 1) acro_bg.SetActive(true);
        if (current_last_death == 2) ari_bg.SetActive(true);
        if (current_last_death == 3) phobo_bg.SetActive(true);
        if (current_last_death == 4) than_bg.SetActive(true);
    }
}