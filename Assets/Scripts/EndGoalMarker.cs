using UnityEngine;
using UnityEngine.UI;

public class EndGoalMarker : MonoBehaviour
{
    public Image img;
    public Transform endGoal;
    public Camera playerCam;

    void Update()
    {
        float minX = img.GetPixelAdjustedRect().width / 2;
        float maxX = Screen.width - minX;

        float minY = img.GetPixelAdjustedRect().width / 2;
        float maxY = Screen.height - minY;

        Vector2 pos = playerCam.WorldToScreenPoint(endGoal.position);

        if (Vector3.Dot((endGoal.position - transform.position), transform.forward) < 0)
        {
            if(pos.x < Screen.width / 2)
            {
                pos.x = maxX;
            }
            else
            {
                pos.x = minX;
            }
        }

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        img.transform.position = pos;
    }
}
