using UnityEngine;

public class followPlatform : MonoBehaviour
{
    public Transform target;
    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            transform.position = target.position;
        }
    }
}
