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
        //temporary failstate debug
        if (localCof < 0 && localDia < 0)
        {
            sceneCon.Lose();
        }
        //temporary coffee score subtraction debug
        if (Input.GetKeyDown(KeyCode.C))
        {
            subCoffee();
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            subDialogue();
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
