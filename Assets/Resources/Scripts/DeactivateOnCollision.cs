using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DeactivateOnCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        // Deactivate this object when it collides with anything
        gameObject.SetActive(false);
    }

    // If you're using triggers instead of physics collisions:
    // private void OnTriggerEnter(Collider other)
    // {
    //     gameObject.SetActive(false);
    // }
}