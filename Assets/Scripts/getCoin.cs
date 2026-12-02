using UnityEngine;

public class getCoin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("getCoin"))
        {
            Destroy(other.gameObject);
        }

    }
}
