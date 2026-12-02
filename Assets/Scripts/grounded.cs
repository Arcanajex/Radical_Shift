using UnityEngine;
using System.Collections.Generic;


public class grounded : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    Collider hitbox;
    GameObject player;
    [SerializeField] private MonoBehaviour playerScript;
    void Start()
    {
        player = GameObject.Find("player");
        hitbox = GetComponent<Collider>();
        playerScript = player.GetComponent<MonoBehaviour>();

    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        //if the platform landed on has the tag "MovingPlatform" then set the player as a child of the platform
        if (other.CompareTag("MovingPlatform"))
        {
            player.transform.parent = other.transform;
        }
        playerScript.Invoke("isgrounded", 0f);

        
    }


    private void OnTriggerExit(Collider other)
    {
        //if the platform exited has the tag "MovingPlatform" then set the player as a child of the platform
        if (other.CompareTag("MovingPlatform"))
        {
            player.transform.parent = null;
        }
        playerScript.Invoke("notgrounded", 0f);
    }
}
