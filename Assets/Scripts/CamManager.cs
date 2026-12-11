using UnityEngine;

public class CamManager : MonoBehaviour
{
    [SerializeField] private Transform target;
    private Vector3 _offset;

    // gets the offset of the camera from the character
    private void Awake()
    {
        _offset = transform.position - target.position;
    }

    // applies the offset to the camera + the player position
    private void LateUpdate()
    {
        transform.position = target.position + _offset;
    }
}
