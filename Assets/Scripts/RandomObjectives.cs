using UnityEngine;
using TMPro;

public class RandomObjectives : MonoBehaviour
{
    // intialise variables
    public GameObject parentObject;
    public TextMeshProUGUI totalOBIndicator;

    private float currentObjectiveCount;
    public static float possibleObjectiveCap;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // determine total possible delivery locations and write to the scoreHUD counter
        possibleObjectiveCap = Mathf.Floor(parentObject.transform.childCount / 3);
        totalOBIndicator.text = (possibleObjectiveCap + " Total Deliveries!");


        //Functions
        iterate();
    }




    // Iterates over each Building Object and assigns "ObjectivePOI" Tag randomly.
    void iterate()
    {
        foreach (Transform child in parentObject.transform)
        {
            if (currentObjectiveCount < possibleObjectiveCap)
            {
                if ((Random.Range(0,2)) == 1)
                {
                    // Change tag to allow it to be clicked on by ObjectiveClickDetect script
                    child.gameObject.tag = "ObjectivePOI";
                    Material childMat = child.GetComponent<Renderer>().material;

                    //Highlight colour application
                    childMat.EnableKeyword("_EMISSION");
                    childMat.SetColor("_EmissionColor", Color.softBlue);

                    currentObjectiveCount += 1;
                    
                    // Debug code. Uncomment to use.
                    // Debug.Log(child.name + " is an Objective! Current Object Count: " + currentObjectiveCount);
                }
            }
            else
            {
                // if cap is reached on next check, stop the loop
                break;
            }
        }
    }
}
