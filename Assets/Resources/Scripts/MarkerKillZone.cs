using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MarkerKillZone : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnTriggerEnter(Collider other)
    {
        // Optional: only destroy objects with a specific tag
        if (other.CompareTag("Missile"))
        {
            Destroy(other.gameObject);
        }
    }
}
