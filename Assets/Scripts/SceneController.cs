using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SceneController : SaveData
{
    public List<CharController> customers = new List<CharController>();
    public List<Drawer> drawers = new List<Drawer>();
    public Image morning_bg;
    public Image afternoon_bg;
    public Image night_bg;
    public PatienceIcon patience_counter;
    public OrderTicket order_ticket;
    protected internal float time;
    public int day_number;

    protected override void Start()
    {
        current_last_day = day_number;
        SaveFile(new Dictionary<string, int> { { "last_day", current_last_day } });
        base.Start();
    }

    protected virtual void Update()
    {
        time += Time.deltaTime;
        //print(time);
    }

    public virtual void NextCustomer()
    {
        // Override on a per-controller basis
        print("Next customer");
        ScoreManager.Instance.resetLocals();
    }

    public virtual int GetCurrentCustomer()
    {
        // Override on a per-controller basis
        return 0;
    }

    public virtual void Lose()
    {
        SaveFile(new Dictionary<string, int> { { "last_death", current_last_death } });
        ScoreManager.Instance.lose();
    }

    // Close all drawers
    public void CloseAll()
    {
        foreach (var d in drawers)
        {
            d.Close();
        }
    }

    // Open all drawers
    public void OpenAll()
    {
        foreach (var d in drawers)
        {
            d.Open();
        }
    }
}
