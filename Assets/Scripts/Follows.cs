using UnityEngine;

public class Follows : TouchManager
{
    protected override void Update()
    {
        this.transform.position = touch_point;
    }
}
