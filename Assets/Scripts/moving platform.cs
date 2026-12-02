using UnityEngine;

public class movingplatform : MonoBehaviour
{
    public UnityEngine.Vector3 amount;

    public Vector3 currentPos;

    public float time;
    void Start()
    {
        currentPos = transform.localPosition;
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.localPosition = Vector3.Lerp(currentPos, currentPos + amount, Mathf.PingPong(Time.time * time, 1));
    }
}
