using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class cameraController : MonoBehaviour
{
    Transform player;
    GameObject Player;
    MonoBehaviour playerscript;
    public Quaternion targetRotation;

    public bool works = false;

    public float rotationSpeed = 180f; // Adjust this value to control the speed of the camera rotation

    public float rotationAngle = 45.0f; // Adjust this value to control the angle of the camera rotation
    public float followSpeed = 20.0f; // Adjust this value to control the speed of the camera follow

    bool resetRequired = false;
    inputSystem playerInput;

    void Start()
    {
        targetRotation = transform.rotation;
        player = GameObject.Find("player").transform;
        Player = GameObject.Find("player");
        playerscript = Player.GetComponent<MonoBehaviour>();
        playerInput = new inputSystem();
        playerInput.Player.Enable();
        playerInput.Player.CamTurnLeft.started += cameraInput;
        playerInput.Player.CamTurnRight.started += cameraInput;
        playerInput.Player.CamTurnLeft.canceled += camReset;
        playerInput.Player.CamTurnRight.canceled += camReset;
    }

    //the idea is to have the camera follow the player in a smooth way using lerp, the camera rotation has 8 different rotation states, each state is a different rotation of the camera, the camera will rotate to the next state when the player rotates, the camera will rotate to the previous state when the player rotates in the opposite direction, the camera will rotate to the next state when the player rotates in the same direction, the camera will rotate to the previous state when the player rotates in the opposite direction, the camera will rotate to the next state when the player rotates in the same direction, the camera will rotate to the previous state when the player rotates in the opposite direction, the camera will rotate to the next state when the player rotates in the same direction, and so on.
    void LateUpdate()
    {
        playerscript.Invoke("updateDirectionProxy", 0f);
        transform.position = player.position;
        //if (transform.rotation.eulerAngles.y != targetRotation.rotation.eulerAngles.y)
        //{
        //    if (transform.rotation.eulerAngles.y < targetRotation.rotation.eulerAngles.y)
        //    { transform.Rotate(rotationSpeed * Time.deltaTime); }
        //    else if (transform.rotation.eulerAngles.y > targetRotation.rotation.eulerAngles.y)
        //    { transform.Rotate(-rotationSpeed * Time.deltaTime); }
        //}
        transform.rotation = Quaternion.RotateTowards(
        transform.rotation,
        targetRotation,
        rotationSpeed * Time.deltaTime);
        

        //transform.position = Vector3.Lerp(transform.position, player.position, followSpeed * Time.deltaTime);
    }

    void cameraInput(InputAction.CallbackContext context)
    {
        if (context.action.name == "CamTurnLeft" && context.started && !resetRequired)
        {
            // Rotate the camera to the left
            rotateCamA(-rotationAngle);

        }
        else if (context.action.name == "CamTurnRight" && context.started && !resetRequired)
        {
            // Rotate the camera to the right
            rotateCamA(rotationAngle);
        }
        
        resetRequired = true;
        //reset required is used to stop the camera from rotating forever when the player is holding down the camera rotation button, it will reset itself when the player releases the button

    }

    //public void rotateCamA(float angle)
    //{
    //    //transform.RotateAround(player.position, Vector3.up, angle);
    //    //smoothly rotate the camera around the player using slerp by the angle given
    //    targetRotation = Quaternion.Euler(0, targetRotation.eulerAngles.y + angle, 0);


    //}

    //public void rotateCam0()
    //{
    //    //set camera angle to 0 degrees
    //    transform.rotation = Quaternion.Euler(0f, 0f, 0f);
    //    works = true;

    //}

    //public void rotateCam90()
    //{
    //    //set camera angle to 0 degrees
    //    transform.rotation = Quaternion.Euler(0f, 90f, 0f);
    //    works = true;
    //}

    //public void rotateCamREV90()
    //{
    //    //set camera angle to 0 degrees
    //    transform.rotation = Quaternion.Euler(0f, -90f, 0f);
    //    works = true;
    //}

    //public void rotateCam180()
    //{
    //    //set camera angle to 0 degrees
    //    transform.rotation = Quaternion.Euler(0f, 180f, 0f);
    //    works = true;
    //}
    float targetYaw;   // add this field, and set targetYaw = transform.eulerAngles.y in Start

    public void rotateCamA(float angle)
    {
        targetYaw += angle;
        targetRotation = Quaternion.Euler(0f, targetYaw, 0f);
    }

    public void rotateCam0() { SetYaw(0f); }
    public void rotateCam90() { SetYaw(90f); }
    public void rotateCamREV90() { SetYaw(-90f); }
    public void rotateCam180() { SetYaw(180f); }

    void SetYaw(float yaw)
    {
        targetYaw = yaw;
        
        targetRotation = Quaternion.Euler(0f, targetYaw, 0f);
        works = true;
    }

    public float getYaw()
    {
        return targetYaw;
    }




    public void updateDirectionProxy()
    {
        playerscript.Invoke("updateDirection", 0f);
        //playerscript.Invoke("MovementRedirection", 0f);
    }

    void camReset(InputAction.CallbackContext context)
    {
        resetRequired = false;
    }
}
