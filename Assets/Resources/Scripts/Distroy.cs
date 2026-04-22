using UnityEngine;

public class Distroy : MonoBehaviour
{
    public float destroyDelay =100f;

    void Start()
    {
        Destroy(gameObject, destroyDelay);
    }

}