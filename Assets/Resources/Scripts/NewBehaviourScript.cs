using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class DestroyOnTrigger : MonoBehaviour
{
    void Awake()
    {
        // Ensure trigger is enabled
        GetComponent<BoxCollider>().isTrigger = true;

        // Ensure Rigidbody is set up
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;     // optional
        rb.isKinematic = true;     // recommended for trigger zones
    }

    void OnTriggerEnter(Collider other)
    {
        // Destroy the object that enters the trigger
        Destroy(other.gameObject);
    }
}