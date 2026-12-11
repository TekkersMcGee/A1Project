using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    // Initialise variables
    public float targetTime = 60f;

    public TextMeshProUGUI timer;
    public GameObject HUD;

    public static bool endSeq = false;

    // On start, set the endSequence to false to prevent game from being uninteractabke when reloading from menu.
    private void Start()
    {
        endSeq = false;
    }

    // Update is called once per frame
    void Update()
    {
        // Decrease targetTime while it is above zero, and convert the float value into a single integer to display
        if(targetTime >= 0)
        {
            targetTime -= Time.deltaTime;
            int second = Mathf.CeilToInt(targetTime);
            timer.text = second.ToString();
        }
        else
        {
            // Run the end sequence
            timerEnd();
        }
    }

    void timerEnd()
    {
        if (endSeq == false)
        { 
            // Display timer "Time's Up!" message
            timer.text = "TIME'S UP";
            timer.color = Color.red;
            endSeq = true;
            HUD.SetActive(false);
        }

    }
}
