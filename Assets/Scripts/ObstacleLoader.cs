using UnityEngine;

public class ObstacleLoader : MonoBehaviour
{
    public GameObject loadObject;
    public GameObject spawnPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject loadedObject = Instantiate(loadObject);
        loadedObject.transform.position = spawnPoint.transform.position;
    }

}
