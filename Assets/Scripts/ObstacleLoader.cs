using UnityEngine;

public class ObstacleLoader : MonoBehaviour
{
    public GameObject parentObject;
    public GameObject obstacle1;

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
                GameObject loadedObject = Instantiate(obstacle1);
                loadedObject.transform.position = child.transform.position;

                Debug.Log("Obstacle '" + obstacle1.name + "' Has Been Added at " + child.name);
            }
        }
    }
}
