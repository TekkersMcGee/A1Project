using UnityEngine;

public class PathFollower : MonoBehaviour
{
    public Transform[] activeVehicles;
    public Transform[] waypoints;
    public float pathSpeed = 5f;
    public bool loop = true;

    private int[] currPathIndices;

    void Start()
    {
        if (activeVehicles == null || waypoints == null || waypoints.Length == 0) return;

        currPathIndices = new int[activeVehicles.Length];

        for (int i = 0; i < activeVehicles.Length; i++)
        {
            if (activeVehicles[i] != null)
            {
                int closestIndex = GetNearestWPI(activeVehicles[i].position);
                activeVehicles[i].position = waypoints[closestIndex].position;

                int nextIndex = closestIndex + 1;

                if (nextIndex >= waypoints.Length)
                {
                    if (loop)
                    {
                        activeVehicles[i].position = waypoints[0].position;
                        nextIndex = 1;
                    }
                }

                currPathIndices[i] = nextIndex;
            }
        }
    }

    void Update()
    {
        for (int i = 0; i < activeVehicles.Length; i++)
        {
            Transform currentVehicle = activeVehicles[i];
            int targetIndex = currPathIndices[i];

            if (currentVehicle == null || targetIndex >= waypoints.Length) continue;

            Transform targetWP = waypoints[targetIndex];

            currentVehicle.position = Vector3.MoveTowards(currentVehicle.position,targetWP.position, pathSpeed * Time.deltaTime);

            
            if (Vector3.Distance(currentVehicle.position, targetWP.position) < 0.01f)
            {
                currPathIndices[i]++;

                if (currPathIndices[i] >= waypoints.Length && loop)
                {
                    currentVehicle.position = waypoints[0].position;
                    currPathIndices[i] = 1;
                }
            }
        }
    }

    private int GetNearestWPI(Vector3 position)
    {
        int closestIndex = 0;
        float closestDistance = Mathf.Infinity;

        for (int i = 0; i < waypoints.Length; i++)
        {
            float dist = Vector3.Distance(position, waypoints[i].position);
            if (dist < closestDistance)
            {
                closestDistance = dist;
                closestIndex = i;
            }
        }
        return closestIndex;
    }
}