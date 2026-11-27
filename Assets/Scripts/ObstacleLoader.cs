using UnityEngine;

public class ObstacleLoader : MonoBehaviour
{
    public GameObject parentObject;
    public GameObject loadObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //GameObject loadedObject = Instantiate(loadObject);
        //loadedObject.transform.position = spawnPoint.transform.position;
        iterate();
    }

    void iterate()
    {
        foreach (Transform child in parentObject.transform)
        {
            if ((Random.Range(0,2)) == 1)
            {
                GameObject loadedObject = Instantiate(loadObject);
                loadedObject.transform.position = child.transform.position;
            }
        }
    }
}
