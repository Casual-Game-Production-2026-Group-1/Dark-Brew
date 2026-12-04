using UnityEngine;
using static Utilities;

public class Ingredient : Draggable
{
    public string ingredient_name = "[Ingredient name]";
    public string ingredient_type = "[Roast, Powder, Syrup, Milk, None]";
    public bool addable_to_coffee = true;
    public bool kill_on_add = false;
    bool overlapping = false;
    GameObject overlapping_object;
    public AudioClip add_to_coffee_sound;
    public AudioClip add_to_appliance_sound;
    protected override void Dropped()
    {
        if (overlapping)
        {
            print(overlapping_object.name);
            // If we're overlapping an appliance and the ingredient is valid, activate it
            Appliance overlapping_appliance = overlapping_object.GetComponent<Appliance>();
            if (overlapping_appliance != null && overlapping_appliance.ingredients.Contains(ingredient_name))
            {
                overlapping_appliance.DropActivate(ingredient_name, this.gameObject);
                if (audio_source != null && add_to_appliance_sound != null)
                {
                    PlayOneShotRandomPitch(audio_source, add_to_appliance_sound);
                }
                if (kill_on_add)
                {
                    Destroy(gameObject);
                }
            }
            // If we're overlapping a coffee and the ingredient isn't already added, add it
            Coffee overlapping_coffee = overlapping_object.GetComponent<Coffee>();
            if (addable_to_coffee && overlapping_coffee != null && !overlapping_coffee.ingredients.Contains(ingredient_name))
            {
                overlapping_coffee.AddToCoffee(ingredient_name, ingredient_type);
                if (audio_source != null && add_to_coffee_sound != null)
                {
                    PlayOneShotRandomPitch(audio_source, add_to_coffee_sound);
                }
                if (kill_on_add)
                {
                    Destroy(gameObject);
                }
            }
        }
        print(ingredient_name + " dropped!");
        base.Dropped();
    }

    // Set if ingredient is overlapping coffee
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (grabbed)
        {
            if (other.gameObject.layer == 3 || other.gameObject.layer == 7)
            {
                overlapping = true;
                overlapping_object = other.gameObject;
                print(ingredient_name + " overlapping " + other.gameObject.name);
            }
        }
    }

    // Set if ingredient stopped overlapping coffee
    private void OnTriggerExit2D(Collider2D other)
    {
        if (grabbed)
        {
            if ((other.gameObject.layer == 3 || other.gameObject.layer == 7) && overlapping_object == other.gameObject)
            {
                overlapping = false;
                overlapping_object = null;
                print(ingredient_name + " stopped overlapping " + other.gameObject.name);
            }
        }
    }
}
