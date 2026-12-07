using UnityEngine;

public class PatienceIcon : MonoBehaviour
{
    public GameObject calm;
    public GameObject impatient;
    public GameObject angry;
    public float magnitude = 1;
    public float frequency = 1;
    float patience = 0;
    float patience_ratio;
    Vector3 init_pos;

    void Start()
    {
        init_pos = this.gameObject.transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (patience >= patience_ratio * 2.0f)
        {
            calm.SetActive(false);
            impatient.SetActive(false);
            angry.SetActive(true);
            magnitude = 3.0f;
            frequency = 5.0f;
        }
        else if (patience >= patience_ratio)
        {
            calm.SetActive(false);
            impatient.SetActive(true);
            angry.SetActive(false);
            magnitude = 4.0f;
            frequency = 2.0f;
        }
        else
        {
            calm.SetActive(true);
            impatient.SetActive(false);
            angry.SetActive(false);
            magnitude = 5.0f;
            frequency = 1.0f;
        }
        this.gameObject.transform.localPosition = new Vector3(init_pos.x + (magnitude * Mathf.Sin(Time.time * frequency) * -1), init_pos.y, init_pos.z);
    }

    public void Refresh(float new_max)
    {
        patience = 0;
        patience_ratio = new_max / 3.0f;
    }

    public void UpdatePatience(float new_pat)
    {
        patience = new_pat;
    }
}
