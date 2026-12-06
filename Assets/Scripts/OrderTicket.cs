using System.Collections.Generic;
using UnityEngine;

public class OrderTicket : MonoBehaviour
{
    // Roast refs
    public GameObject light_roast;
    public GameObject medium_roast;
    public GameObject dark_roast;

    // Brew refs
    public GameObject light_brew;
    public GameObject medium_brew;
    public GameObject dark_brew;

    // Ingredient refs
    public GameObject nut_milk;
    public GameObject animal_milk;
    public GameObject ice;
    public GameObject chocolate;
    public GameObject sugar;
    public GameObject caramel;
    public GameObject cinnamon;
    public GameObject salt;
    public GameObject nutmeg;
    public GameObject espresso;

    // Text ref
    public UnityEngine.UI.Text customer_name;

    public bool start_hidden = true;

    private Vector3 init_pos;

    void Start()
    {
        init_pos = this.gameObject.transform.position;
        ResetOrder();

        if (start_hidden)
        {
            Hide();
        }
    }

    public void UpdateOrder(List<string> order, string order_name = "")
    {
        ResetOrder();
        customer_name.text = order_name;
        foreach (string item in order)
        {
            if (item == "light_roast")
            {
                light_roast.SetActive(true);
            }
            else if (item == "medium_roast")
            {
                light_roast.SetActive(true);
                medium_roast.SetActive(true);
            }
            else if (item == "dark_roast")
            {
                light_roast.SetActive(true);
                medium_roast.SetActive(true);
                dark_roast.SetActive(true);
            }
            else if (item == "light_brew")
            {
                light_brew.SetActive(true);
            }
            else if (item == "medium_brew")
            {
                light_brew.SetActive(true);
                medium_brew.SetActive(true);
            }
            else if (item == "dark_brew")
            {
                light_brew.SetActive(true);
                medium_brew.SetActive(true);
                dark_brew.SetActive(true);
            }
            else if (item == "ice")
            {
                ice.SetActive(true);
            }
            else if (item == "cinnamon")
            {
                cinnamon.SetActive(true);
            }
            else if (item == "nutmeg")
            {
                nutmeg.SetActive(true);
            }
            else if (item == "salt")
            {
                salt.SetActive(true);
            }
            else if (item == "sugar")
            {
                sugar.SetActive(true);
            }
            else if (item == "caramel")
            {
                caramel.SetActive(true);
            }
            else if (item == "chocolate")
            {
                chocolate.SetActive(true);
            }
            else if (item == "espresso_shot")
            {
                espresso.SetActive(true);
            }
            else if (item == "animal_milk")
            {
                animal_milk.SetActive(true);
            }
            else if (item == "nut_milk")
            {
                nut_milk.SetActive(true);
            }
        }
    }

    public void ResetOrder()
    {
        light_roast.SetActive(false);
        medium_roast.SetActive(false);
        dark_roast.SetActive(false);
        light_brew.SetActive(false);
        medium_brew.SetActive(false);
        dark_brew.SetActive(false);
        nut_milk.SetActive(false);
        animal_milk.SetActive(false);
        ice.SetActive(false);
        chocolate.SetActive(false);
        sugar.SetActive(false);
        caramel.SetActive(false);
        cinnamon.SetActive(false);
        salt.SetActive(false);
        nutmeg.SetActive(false);
        espresso.SetActive(false);

        customer_name.text = "";
    }

    public void Hide()
    {
        this.gameObject.transform.position = new Vector3(-9999f, -9999f, -9999f);
    }

    public void Unhide()
    {
        this.gameObject.transform.position = init_pos;
    }
}
