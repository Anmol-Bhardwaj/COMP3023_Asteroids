using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public float spawnInterval = 2f;
    public float spawnDistance = 8f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnAsteroid), 1f, spawnInterval);
    }

    void SpawnAsteroid()
    {
        Vector2 spawnDirection = Random.insideUnitCircle.normalized;
        Vector2 spawnPosition = spawnDirection * spawnDistance;

        GameObject asteroid = Instantiate(
            asteroidPrefab,
            spawnPosition,
            Quaternion.identity
        );

        Rigidbody2D rb = asteroid.GetComponent<Rigidbody2D>();

        Vector2 moveDirection = -spawnDirection;
        rb.AddForce(moveDirection * 3f, ForceMode2D.Impulse);
    }
}
