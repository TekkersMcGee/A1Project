using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{

    public float targetTime = 60f;

    public TextMeshProUGUI timer;
    public GameObject HUD;

    public static bool endSeq = false;

    private void Start()
    {
        endSeq = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(targetTime >= 0)
        {
            targetTime -= Time.deltaTime;
            int second = Mathf.CeilToInt(targetTime);
            timer.text = second.ToString();
        }
        else
        {
            timerEnd();
        }
    }

    void timerEnd()
    {
        if (endSeq == false)
        {
            timer.text = "TIME'S UP";
            timer.color = Color.red;
            endSeq = true;
            HUD.SetActive(false);
        }

    }
}
