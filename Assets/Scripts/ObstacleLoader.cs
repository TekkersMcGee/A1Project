using UnityEngine;
using UnityEditor;

public class ObstacleLoader : MonoBehaviour
{
    public GameObject container;
    public GameObject parentObject;

    public GameObject[] obstacles;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Iterate();
    }

    void Iterate()
    {
        foreach (Transform child in parentObject.transform)
        {
            if ((Random.Range(0,2)) == 1)
            {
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
    
    void ApplyPrefabs(Transform child, GameObject prefabRef)
    {
        GameObject loadedObject = Instantiate(prefabRef);
        loadedObject.transform.parent = container.transform;
        loadedObject.transform.position = child.transform.position;

        Debug.Log("Obstacle '" + prefabRef.name + "' Has Been Added at " + child.name);
    }
}
