using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Utilities;

public class MainMenu : MonoBehaviour
{
    public DayButton day1;
    public DayButton day2;
    public DayButton day3;
    public DayButton day4;
    public DayButton day5;
    public DayButton endless;
    public GameObject title;
    public GameObject main_menu;
    public GameObject days;
    public GameObject back;
    protected AudioSource audio_source;
    public AudioClip button_sound;
    public AudioClip cancel_sound;
    void Start()
    {
        audio_source = Object.FindAnyObjectByType<AudioSource>();
    }
    public void ButtonSound()
    {
        PlayOneShotRandomPitch(audio_source, button_sound);
    }
    public void CancelSound()
    {
        PlayOneShotRandomPitch(audio_source, cancel_sound);
    }
    public void Play()
    {
        SceneManager.LoadScene("TestScene");
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void Back()
    {
        title.SetActive(false);
        days.SetActive(false);
        main_menu.SetActive(true);
        back.SetActive(false);
    }

    public void Days()
    {
        main_menu.SetActive(false);
        days.SetActive(true);
        back.SetActive(true);
    }

    public void Day1()
    {
        if (day1.interactable)
        {
            ButtonSound();
            SceneManager.LoadScene("Day1");
        }
        else CancelSound();
    }
    public void Day2()
    {
        if (day2.interactable)
        {
            ButtonSound();
            SceneManager.LoadScene("Day2");
        }
        else CancelSound();
    }
    public void Day3()
    {
        if (day3.interactable)
        {
            ButtonSound();
            SceneManager.LoadScene("Day3");
        }
        else CancelSound();
    }
    public void Day4()
    {
        if (day4.interactable)
        {
            ButtonSound();
            SceneManager.LoadScene("Day4");
        }
        else CancelSound();
    }
    public void Day5()
    {
        if (day5.interactable)
        {
            ButtonSound();
            SceneManager.LoadScene("Day5");
        }
        else CancelSound();
    }
    public void Endless()
    {
        if (endless.interactable)
        {
            ButtonSound();
            SceneManager.LoadScene("Endless");
        }
        else CancelSound();
    }
}