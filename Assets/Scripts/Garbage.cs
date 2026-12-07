using UnityEngine;

public class Garbage : Appliance
{
    public override void DropActivate(string input_name, GameObject activator)
    {
        Coffee activating_coffee = activator.GetComponent<Coffee>();
        if (activating_coffee != null)
        {
            activating_coffee.Reset();
            print("Trashed coffee");
        }
        base.DropActivate(input_name, activator);
    }
}
