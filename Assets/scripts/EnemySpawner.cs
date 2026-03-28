using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 2f;
    public float minDistanceFromPlayer = 3f;

    // Screen boundaries (adjust based on your camera)
    public float leftBound = -8f;
    public float rightBound = 8f;
    public float topBound = 5f;
    public float bottomBound = -5f;

    private Transform player;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        InvokeRepeating("SpawnEnemy", 1f, spawnInterval);
    }

    void SpawnEnemy()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
            return;

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
            else
            {
                return;
            }
        }

        Vector3 spawnPosition;
        bool validPosition = false;
        int attempts = 0;
        int maxAttempts = 20;

        while (!validPosition && attempts < maxAttempts)
        {
            // Choose which edge to spawn from (0=left, 1=right, 2=top, 3=bottom)
            int edge = Random.Range(0, 4);

            switch (edge)
            {
                case 0: // Left edge
                    spawnPosition = new Vector3(leftBound, Random.Range(bottomBound, topBound), 0);
                    break;
                case 1: // Right edge
                    spawnPosition = new Vector3(rightBound, Random.Range(bottomBound, topBound), 0);
                    break;
                case 2: // Top edge
                    spawnPosition = new Vector3(Random.Range(leftBound, rightBound), topBound, 0);
                    break;
                default: // Bottom edge
                    spawnPosition = new Vector3(Random.Range(leftBound, rightBound), bottomBound, 0);
                    break;
            }

            // Check distance from player
            float distanceToPlayer = Vector2.Distance(spawnPosition, player.position);

            if (distanceToPlayer >= minDistanceFromPlayer)
            {
                validPosition = true;
                Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            }

            attempts++;
        }

        // Fallback: spawn at left or right edge
        if (!validPosition)
        {
            Vector3 fallbackPosition = new Vector3(
                Random.Range(0, 2) == 0 ? leftBound : rightBound,
                Random.Range(bottomBound, topBound),
                0
            );
            Instantiate(enemyPrefab, fallbackPosition, Quaternion.identity);
        }
    }

    // Visualize spawn boundaries in editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(new Vector3(leftBound, topBound, 0), new Vector3(rightBound, topBound, 0));
        Gizmos.DrawLine(new Vector3(leftBound, bottomBound, 0), new Vector3(rightBound, bottomBound, 0));
        Gizmos.DrawLine(new Vector3(leftBound, topBound, 0), new Vector3(leftBound, bottomBound, 0));
        Gizmos.DrawLine(new Vector3(rightBound, topBound, 0), new Vector3(rightBound, bottomBound, 0));
    }
}