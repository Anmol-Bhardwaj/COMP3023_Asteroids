using UnityEngine;

public class GravityWell : MonoBehaviour
{
    public float pullForce = 20f;

    void OnTriggerStay2D(Collider2D other)
    {
        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            Vector2 direction = (transform.position - other.transform.position).normalized;
            rb.AddForce(direction * pullForce);
        }
    }
}