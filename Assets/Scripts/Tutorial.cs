using System.Collections.Generic;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
    public List<GameObject> panels = new List<GameObject>();
    public CharController first_customer;
    int current_panel = 0;
    bool first_progress = true;
    bool coffee_progress = false;
    bool brewer_progress = false;
    bool additions_progress = false;
    float old_ignore_mod;
    void Start()
    {
        foreach (GameObject panel in panels)
        {
            panel.SetActive(false);
        }
        panels[0].SetActive(true);

        old_ignore_mod = first_customer.ignore_modifier;
    }
    public void Progress()
    {
        if (first_progress)
        {
            first_progress = false;
            first_customer.ignore_modifier = 0;
        }
        panels[current_panel].SetActive(false);
        current_panel += 1;
        if (current_panel < panels.Count)
        {
            panels[current_panel].SetActive(true);
        }
        else
        {
            first_customer.ignore_modifier = old_ignore_mod;
        }
    }

    public void CoffeeProgress()
    {
        if (!first_progress && !coffee_progress)
        {
            coffee_progress = true;
            panels[current_panel].SetActive(false);
            current_panel = 5;
            panels[current_panel].SetActive(true);
        }
    }

    public void BrewerProgress()
    {
        if (coffee_progress && !brewer_progress)
        {
            brewer_progress = true;
            panels[current_panel].SetActive(false);
            current_panel = 10;
            panels[current_panel].SetActive(true);
        }
    }

    public void AdditionsProgress()
    {
        if (brewer_progress && !additions_progress)
        {
            additions_progress = true;
            panels[current_panel].SetActive(false);
            current_panel = 13;
            panels[current_panel].SetActive(true);
        }
    }
}
