using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float followSpeed = 5.0f; // Adjust this value to control the speed of the camera follow
    //public Vector3 offset = new Vector3(0, 5, -10); // Adjust this value to control the camera's offset from the player
    public Transform positiontarget;
    public Transform rotationtarget;
    public float rotSmooth = 5.0f; // Adjust this value to control the speed of the camera rotation
    void Start()
    {
        positiontarget = GameObject.Find("TRGT").transform;
        //offset = transform.position - positiontarget.position;
        rotationtarget = GameObject.Find("cameraHolder").transform;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, positiontarget.position, followSpeed * Time.deltaTime);
       
       
    }

    private void LateUpdate()
    {
       // transform.LookAt(rotationtarget);
        Quaternion desiredRot = Quaternion.LookRotation(rotationtarget.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, rotSmooth * Time.deltaTime);
    }
}
