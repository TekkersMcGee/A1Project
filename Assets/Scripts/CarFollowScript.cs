using UnityEngine;

public class CarFollowScript : MonoBehaviour
{
    public Transform[] cars;
    public Transform[] waypoints;

    public float moveSpeed = 5f;
    private float rotationSpeed = 15f;

    private int[] currWPIndices;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currWPIndices = new int[cars.Length];

        for (int i = 0; i < cars.Length; i++)
        {
            int closestIndex = NearestWPI(cars[i]);
            cars[i].position = waypoints[closestIndex].position;

            int nextIndex = closestIndex + 1;

            if (nextIndex >= waypoints.Length)
            {
                cars[i].position = waypoints[0].position;
                nextIndex = 0;
            }
            currWPIndices[i] = nextIndex;
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < cars.Length; i++)
        {
            Transform targetWaypoint = waypoints[currWPIndices[i]];
            cars[i].position = Vector3.MoveTowards(cars[i].position, targetWaypoint.position, moveSpeed * Time.deltaTime);

            var lookPos = targetWaypoint.position - cars[i].position;
            lookPos.y = 0;
            
            if (lookPos.sqrMagnitude > .01f)
            {
                Quaternion rotation = Quaternion.LookRotation(lookPos) * Quaternion.Euler(0, 90, 0);
                cars[i].rotation = Quaternion.Slerp(cars[i].rotation, rotation, Time.deltaTime * rotationSpeed);
            }

            if (Vector3.Distance(cars[i].position, targetWaypoint.position) < 0.01f)
            {
                currWPIndices[i]++;

                if (currWPIndices[i] >= waypoints.Length)
                {
                    cars[i].position = waypoints[0].position;
                    currWPIndices[i] = 0;
                }
            }
        }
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
