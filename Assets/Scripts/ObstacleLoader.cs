using UnityEngine;
using UnityEditor;

public class ObstacleLoader : MonoBehaviour
{
    public GameObject parentObject;

    public GameObject obstacle1;
    public GameObject obstacle2;
    public GameObject obstacle3;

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
                    ApplyPrefabs(child, obstacle1);
                }
                else if ((Random.Range(0, 3)) == 1)
                {
                    ApplyPrefabs(child, obstacle2);
                }
                else
                {
                    ApplyPrefabs(child, obstacle3);
                }
            }
        }
    }
    
    void ApplyPrefabs(Transform child, GameObject prefabRef)
    {
        GameObject loadedObject = Instantiate(prefabRef);
        loadedObject.transform.position = child.transform.position;

        Debug.Log("Obstacle '" + prefabRef.name + "' Has Been Added at " + child.name);
    }
}
