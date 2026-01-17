using UnityEngine;

public class CollisionTest : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D c)
    {
        Debug.Log("COLLISION with " + c.gameObject.name);
    }

    void OnTriggerEnter(Collider c)
    {
        Debug.Log("TRIGGER with " + c.gameObject.name);
    }
}

