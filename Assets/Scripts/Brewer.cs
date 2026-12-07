using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using static Utilities;

public class Brewer : Appliance
{
    public AudioClip completion_sound;
    public Gauge brewer_gauge;
    public float speed = 1.5f;
    bool brewing = false;

    // 0: unbrewed, 1: light_brew, 2: medium_brew, 3: dark_brew, 4: overbrewed
    string brew_state = "unbrewed";
    string roast_type;

    public override void DropActivate(string input_name, GameObject activator)
    {
        // Get the ingredient dropped onto this (only accepts beans)
        Ingredient activating_ingredient = activator.GetComponent<Ingredient>();
        // Start brewing if ingredient is valid
        if (!brewing && activating_ingredient != null)
        {
            brewer_gauge.SetProgress(100.0f, speed);
            // Set roast type
            if (input_name == "light_grounds")
            {
                roast_type = "light_roast";
            }
            else if (input_name == "medium_grounds")
            {
                roast_type = "medium_roast";
            }
            else if (input_name == "dark_grounds")
            {
                roast_type = "dark_roast";
            }
            else
            {
                roast_type = input_name;
            }
            brewing = true;
        }
        // Get the coffee dropped onto this
        Coffee activating_coffee = activator.GetComponent<Coffee>();
        // Stop brewing and fill the cup
        if (brewing && activating_coffee != null)
        {
            // Determine brew progress
            float prog_ratio = brewer_gauge.current_progress / brewer_gauge.max_progress;
            if (prog_ratio <= 0.05)
            {
                brew_state = "unbrewed";
            }
            else if (prog_ratio <= 0.3)
            {
                brew_state = "light_brew";
            }
            else if (prog_ratio <= 0.6)
            {
                brew_state = "medium_brew";
            }
            else if (prog_ratio <= 0.9)
            {
                brew_state = "dark_brew";
            }
            else
            {
                brew_state = "overbrewed";
            }

            activating_coffee.AddToCoffee(roast_type, "Roast");
            activating_coffee.AddToCoffee(brew_state);

            brewer_gauge.SetProgress(0.0f, 9999.0f);

            PlayOneShotRandomPitch(audio_source, completion_sound);

            brewing = false;
        }

        base.DropActivate(input_name, activator);
    }
}
