using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    [Header("Settings")]
    public GameObject target;

    // Update is called once per frame
    void Update()
    {
        transform.position = target.transform.position;
    }
}
