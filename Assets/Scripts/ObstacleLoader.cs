using UnityEngine;
using UnityEditor;

public class ObstacleLoader : MonoBehaviour
{
    // Initialise variables
    public GameObject container;
    public GameObject parentObject;

    public GameObject[] obstacles;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Call function to iterate over each obstacle spawn point
        Iterate();
    }

    void Iterate()
    {
        // Iterate over obstacle spawns
        foreach (Transform child in parentObject.transform)
        {
            // random bool to determine if an obstacle will spawn here
            if ((Random.Range(0,2)) == 1)
            {
                // random number to determine what object in the obstacle list will be spawned here IF applicable
                if ((Random.Range(0,3)) == 0)
                {
                    ApplyPrefabs(child, obstacles[0]);
                }
                else if ((Random.Range(0, 3)) == 1)
                {
                    ApplyPrefabs(child, obstacles[1]);
                }
                else
                {
                    ApplyPrefabs(child, obstacles[2]);
                }
            }
        }
    }
    
    // Clone and place a prefab obstacle at the location passed into the function
    void ApplyPrefabs(Transform child, GameObject prefabRef)
    {
        GameObject loadedObject = Instantiate(prefabRef);
        loadedObject.transform.parent = container.transform;
        loadedObject.transform.position = child.transform.position;

        // Debug console message
        Debug.Log("Obstacle '" + prefabRef.name + "' Has Been Added at " + child.name);
    }
}
