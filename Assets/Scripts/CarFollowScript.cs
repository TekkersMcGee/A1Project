using UnityEngine;

public class CarFollowScript : MonoBehaviour
{
    // arrays to hold the vehicle objects and waypoints in the attached path
    public Transform[] cars;
    public Transform[] waypoints;

    // movement & rotationals speed values
    public float moveSpeed = 20f;
    private float rotationSpeed = 15f;

    // holder array for the current waypoint index for each vehicle
    private int[] currWPIndices;

    // NearestWPI helper method finds nearest waypoint to each vehicle and Start sets the position of the
    // current iteration vehicle to the postion of its nearest waypoint.
    void Start()
    {
        currWPIndices = new int[cars.Length];

        for (int i = 0; i < cars.Length; i++)
        {
            //call helper method
            int closestIndex = NearestWPI(cars[i]);
            // set vehicle start position
            cars[i].position = waypoints[closestIndex].position;

            int nextIndex = closestIndex + 1;

            if (nextIndex >= waypoints.Length)
            {
                cars[i].position = waypoints[0].position;
                nextIndex = 0;
            }
            // nearest waypoint on start = current index, therefore each car's current target index is equal to nextIndex.
            // this is written to the array below.
            currWPIndices[i] = nextIndex;
        }
    }

    
    void Update()
    {
        // iterate through cars array
        for (int i = 0; i < cars.Length; i++)
        {
            // targetWaypoint's index in the "waypoints" array is the value in "currWPIndices" at the index equal to the current increment of "i"
            Transform targetWaypoint = waypoints[currWPIndices[i]];
            
            // set the current car to smooth towards the targetWaypoint
            cars[i].position = Vector3.MoveTowards(cars[i].position, targetWaypoint.position, moveSpeed * Time.deltaTime);
            
            // handle rotation rowards the target in direction of movement
            var lookPos = targetWaypoint.position - cars[i].position;
            lookPos.y = 0;
            if (lookPos.sqrMagnitude > .01f)
            {
                Quaternion rotation = Quaternion.LookRotation(lookPos) * Quaternion.Euler(0, 90, 0);
                cars[i].rotation = Quaternion.Slerp(cars[i].rotation, rotation, Time.deltaTime * rotationSpeed);
            }

            // check if the vehicle has arrived at the waypoint and increment its next index in "currWPIndices"
            if (Vector3.Distance(cars[i].position, targetWaypoint.position) < 0.01f)
            {
                currWPIndices[i]++;

                // set position to the first waypoint if the end is reached
                if (currWPIndices[i] >= waypoints.Length)
                {
                    cars[i].position = waypoints[0].position;
                    currWPIndices[i] = 0;
                }
            }
        }
    }



    // helper method to retrieve closest waypoint to a given vehicle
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
