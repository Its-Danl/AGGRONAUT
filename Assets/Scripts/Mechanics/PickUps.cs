using UnityEngine;

public abstract class PickUps : MonoBehaviour
{

    abstract public void OnPickup(GameObject player);

    public void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            OnPickup(collision.gameObject);
            Destroy(gameObject);
        }

    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            OnPickup(collision.collider.gameObject);
            Destroy(gameObject);
        }
    }
}
