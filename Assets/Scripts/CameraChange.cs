using UnityEngine;

public class CameraChange : MonoBehaviour
{
    Collider hitbox;
    public int angle = 0;
    public bool disabled = false;
    public GameObject cameraHolder;

    float timer = 0f;
    public MonoBehaviour CameraScript;

    

    public bool isEntered = false;
    void Start()
    {
        
        cameraHolder = GameObject.Find("cameraHolder");
        hitbox = GetComponent<Collider>();
        CameraScript = cameraHolder.GetComponent<MonoBehaviour>();
    }
    void Update()
    {
        if (disabled)
        {
            timer += Time.deltaTime;
            if (timer >= 5f) // Adjust the time as needed
            {
                hitbox.enabled = true;
                disabled = false;
                timer = 0f;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isEntered = true;
            switch (angle)
            {
                case 1:
                    CameraScript.Invoke("rotateCam0",0f);
                    break;
                case 2:
                    CameraScript.Invoke("rotateCam90", 0f);
                    break;
                case 3:
                    CameraScript.Invoke("rotateCam180", 0f);
                    break;
                case 4:
                    CameraScript.Invoke("rotateCamREV90", 0f);
                    break;
                default:
                    break;
            }
            CameraScript.Invoke("updateDirectionProxy", 0.1f);
            //disable the collider after the camera has changed to avoid multiple triggers
            hitbox.enabled = false;
            disabled = true;
        }
    }
}
