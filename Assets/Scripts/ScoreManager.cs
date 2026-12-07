using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{

    //Scoremanager
    public static ScoreManager Instance { get; private set; }

    public int coffeeScore = 0;
    public int dialogueScore = 0;
    public int stars = 0;
    public int localCof = 0;
    public int localDia = 0;
    public SceneController sceneCon;
    int customerCount;
    int endlessScore;

    void Awake()
    {
        if (sceneCon != null)
        {
            customerCount = sceneCon.customers.Count;
            Debug.Log(customerCount + " customers.");
        }

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (sceneCon is EndlessController)
        {
            localDia = -1;
            dialogueScore = -1;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //temporary failstate debug
        if (localCof < 0 && localDia < 0)
        {
            sceneCon.Lose();
        }
    }

    public void CalcStars()
    {
        if (coffeeScore / customerCount == 1)
        {
            stars = 1;
        }
        else if (dialogueScore / customerCount == 1)
        {
            stars = 1;
        }
        if (coffeeScore / customerCount == 1 && dialogueScore / customerCount == 1)
        {
            stars = 3;
        }
    }

    public void addCoffee()
    {
        coffeeScore += 1;
        localCof += 1;
    }

    public void addDialogue()
    {
        dialogueScore += 1;
        localDia += 1;
    }

    public void subCoffee()
    {
        coffeeScore -= 1;
        localCof -= 1;
    }

    public void subDialogue()
    {
        dialogueScore -= 1;
        localDia -= 1;
    }

    public void getDialogue(int score)
    {
        if (score > 0)
        {
            addDialogue();
        }
        else if (score < 0)
        {
            subDialogue();
        }
    }

    public void resetLocals()
    {
        localCof = 0;
        if (sceneCon is EndlessController)
        {
            localDia = -1;
            endlessScore += 1;
        }
        else localDia = 0;
    }

    public void dayScore()
    {
        CalcStars();
        print(stars);
        if (sceneCon.day_number == 1)
        {
            sceneCon.current_day1_score = stars;
            sceneCon.SaveFile(new Dictionary<string, int> { { "day1_score", sceneCon.current_day1_score } });
        }
        else if (sceneCon.day_number == 2)
        {
            sceneCon.current_day2_score = stars;
            sceneCon.SaveFile(new Dictionary<string, int> { { "day2_score", sceneCon.current_day2_score } });
        }
        if (sceneCon.day_number == 3)
        {
            sceneCon.current_day3_score = stars;
            sceneCon.SaveFile(new Dictionary<string, int> { { "day1_score", sceneCon.current_day3_score } });
        }
        else if (sceneCon.day_number == 4)
        {
            sceneCon.current_day4_score = stars;
            sceneCon.SaveFile(new Dictionary<string, int> { { "day2_score", sceneCon.current_day4_score } });
        }
        if (sceneCon.day_number == 5)
        {
            sceneCon.current_day5_score = stars;
            sceneCon.SaveFile(new Dictionary<string, int> { { "day1_score", sceneCon.current_day5_score } });
        }
    }

    public void lose()
    {
        if (endlessScore > sceneCon.current_highest_endless)
        {
            sceneCon.current_highest_endless = endlessScore;
            sceneCon.SaveFile(new Dictionary<string, int> { { "highest_endless", sceneCon.current_highest_endless } });
        }
        Debug.Log("You died");
        SceneManager.LoadScene("GameOver");
    }
}
