using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OrderTicket : MonoBehaviour
{
    // Roast refs
    public SpriteRenderer light_roast;
    public SpriteRenderer medium_roast;
    public SpriteRenderer dark_roast;

    // Brew refs
    public SpriteRenderer light_brew;
    public SpriteRenderer medium_brew;
    public SpriteRenderer dark_brew;

    // Ingredient refs
    public SpriteRenderer nut_milk;
    public SpriteRenderer animal_milk;
    public SpriteRenderer ice;
    public SpriteRenderer chocolate;
    public SpriteRenderer sugar;
    public SpriteRenderer caramel;
    public SpriteRenderer cinnamon;
    public SpriteRenderer salt;
    public SpriteRenderer nutmeg;
    public SpriteRenderer espresso;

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
        Color tmp = new Color(1, 1, 1);
        tmp.a = 1;
        foreach (string item in order)
        {
            if (item == "light_roast")
            {
                tmp = light_roast.color;
                tmp.a = 1;
                light_roast.color = tmp;
            }
            else if (item == "medium_roast")
            {
                tmp = light_roast.color;
                tmp.a = 1;
                light_roast.color = tmp;
                tmp = medium_roast.color;
                tmp.a = 1;
                medium_roast.color = tmp;
            }
            else if (item == "dark_roast")
            {
                tmp = light_roast.color;
                tmp.a = 1;
                light_roast.color = tmp;
                tmp = medium_roast.color;
                tmp.a = 1;
                medium_roast.color = tmp;
                tmp = dark_roast.color;
                tmp.a = 1;
                dark_roast.color = tmp;
            }
            else if (item == "light_brew")
            {
                tmp = light_brew.color;
                tmp.a = 1;
                light_brew.color = tmp;
            }
            else if (item == "medium_brew")
            {
                tmp = light_brew.color;
                tmp.a = 1;
                light_brew.color = tmp;
                tmp = medium_brew.color;
                tmp.a = 1;
                medium_brew.color = tmp;
            }
            else if (item == "dark_brew")
            {
                tmp = light_brew.color;
                tmp.a = 1;
                light_brew.color = tmp;
                tmp = medium_brew.color;
                tmp.a = 1;
                medium_brew.color = tmp;
                tmp = dark_brew.color;
                tmp.a = 1;
                dark_brew.color = tmp;
            }
            else if (item == "ice")
            {
                tmp = new Color(1, 1, 1);
                tmp.a = 1;
                ice.color = tmp;
            }
            else if (item == "cinnamon")
            {
                tmp = new Color(1, 1, 1);
                tmp.a = 1;
                cinnamon.color = tmp;
            }
            else if (item == "nutmeg")
            {
                tmp = new Color(1, 1, 1);
                tmp.a = 1;
                nutmeg.color = tmp;
            }
            else if (item == "salt")
            {
                tmp = new Color(1, 1, 1);
                tmp.a = 1;
                salt.color = tmp;
            }
            else if (item == "sugar")
            {
                tmp = new Color(1, 1, 1);
                tmp.a = 1;
                sugar.color = tmp;
            }
            else if (item == "caramel")
            {
                tmp = new Color(1, 1, 1);
                tmp.a = 1;
                caramel.color = tmp;
            }
            else if (item == "chocolate")
            {
                tmp = new Color(1, 1, 1);
                tmp.a = 1;
                chocolate.color = tmp;
            }
            else if (item == "espresso_shot")
            {
                tmp = new Color(1, 1, 1);
                tmp.a = 1;
                espresso.color = tmp;
            }
            else if (item == "animal_milk")
            {
                tmp = new Color(1, 1, 1);
                tmp.a = 1;
                animal_milk.color = tmp;
            }
            else if (item == "nut_milk")
            {
                tmp = new Color(1, 1, 1);
                tmp.a = 1;
                nut_milk.color = tmp;
            }
        }
    }

    public void ResetOrder()
    {
        Color tmp = new Color(1, 1, 1);
        tmp.a = 0;
        tmp = light_roast.color;
        tmp.a = 0;
        light_roast.color = tmp;
        tmp = medium_roast.color;
        tmp.a = 0;
        medium_roast.color = tmp;
        tmp = dark_roast.color;
        tmp.a = 0;
        dark_roast.color = tmp;
        tmp = light_brew.color;
        tmp.a = 0;
        light_brew.color = tmp;
        tmp = medium_brew.color;
        tmp.a = 0;
        medium_brew.color = tmp;
        tmp = dark_brew.color;
        tmp.a = 0;
        dark_brew.color = tmp;
        tmp = new Color(1, 1, 1);
        tmp.a = 0;
        nut_milk.color = tmp;
        animal_milk.color = tmp;
        ice.color = tmp;
        chocolate.color = tmp;
        sugar.color = tmp;
        caramel.color = tmp;
        cinnamon.color = tmp;
        salt.color = tmp;
        nutmeg.color = tmp;
        espresso.color = tmp;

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
