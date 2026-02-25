using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [Header("Asteroid Settings")]
    public bool isLarge = true;
    public GameObject smallAsteroidPrefab;
    public GameObject explosionPrefab;

    [Header("Physics Settings")]
    public float moveForce = 3f;
    public float splitForce = 4f;
    public float lifetime = 8f;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        rb.AddForce(Random.insideUnitCircle.normalized * moveForce, ForceMode2D.Impulse);

        rb.angularVelocity = Random.Range(-120f, 120f);

        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Destroy(collision.gameObject);

            if (isLarge && smallAsteroidPrefab != null)
            {
                SpawnSmallAsteroids();
            }

            if (explosionPrefab != null)
            {
                Instantiate(
                    explosionPrefab,
                    transform.position,
                    Quaternion.identity
                );
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(
                    AudioManager.Instance.explosionSFX
                );
            }

            Destroy(gameObject);
        }
    }

    void SpawnSmallAsteroids()
    {
        Vector2 dir1 = Random.insideUnitCircle.normalized;
        Vector2 dir2 = -dir1;

        for (int i = 0; i < 2; i++)
        {
            Vector2 direction = (i == 0) ? dir1 : dir2;

            Vector2 spawnPos = (Vector2)transform.position + direction * 1.0f;

            GameObject small = Instantiate(
                smallAsteroidPrefab,
                spawnPos,
                Quaternion.identity
            );

            Rigidbody2D rb = small.GetComponent<Rigidbody2D>();

            rb.AddForce(direction * splitForce, ForceMode2D.Impulse);
            rb.angularVelocity = Random.Range(-150f, 150f);
        }
    }
}