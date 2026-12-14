using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    // Initialise variables
    private float timerRaw = 0;
    public static int timerValue;

    public TextMeshProUGUI timer;
    public GameObject HUD;

    // Update is called once per frame
    void Update()
    {
        // Increase time indefinitely until player reaches end
        if (EndGoalReachedManager.gameEnded == false)
        {
            timerRaw += Time.deltaTime;
            timerValue = Mathf.CeilToInt(timerRaw);
            timer.text = timerValue.ToString();
        }

    }
}
