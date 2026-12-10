using UnityEngine;

public class CarFollowScript : MonoBehaviour
{
    public Transform[] cars;
    public Transform[] waypoints;

    public float moveSpeed = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < cars.Length; i++)
        {
            int closestIndex = NearestWPI(cars[i]);
            cars[i].position = waypoints[closestIndex].position;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }




    private int NearestWPI(Transform car)
    {

        int closestIndex = 0;
        float closestDistanceSQR = Mathf.Infinity;

        Vector3 carPos = car.position;

        for (int i = 0; i < waypoints.Length; i++)
        {
            Transform wpCandidate = waypoints[i];
            Vector3 directionOfTarget = wpCandidate.position - carPos;
            float sqrDirToTarget = directionOfTarget.sqrMagnitude;

            if(sqrDirToTarget < closestDistanceSQR)
            {
                closestDistanceSQR = sqrDirToTarget;
                closestIndex = i;
            }
        }
        return closestIndex;
    }
}
