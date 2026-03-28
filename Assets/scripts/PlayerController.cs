using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float shootInterval = 1f;
    public float detectionRange = 5f;
    public float rotationSpeed = 5f;

    private SpriteRenderer spriteRenderer;
    private Color currentColor;
    private Color redColor = Color.red;
    private Color blueColor = Color.blue;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        SetRandomColor();
        StartCoroutine(ShootRoutine());
    }

    void Update()
    {
        RotateTowardNearestEnemy();

        // Check for click anywhere
        if (Input.GetMouseButtonDown(0))
        {
            // Get mouse position in world coordinates
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // Raycast to see what was clicked
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            // Check if we clicked on the player
            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                SetRandomColor();
                Debug.Log("Player clicked! Changing color...");
            }
        }
    }

    void SetRandomColor()
    {
        // Randomly choose between red and blue
        if (currentColor == redColor)
        {
            currentColor = blueColor;
            Debug.Log("Player changed to BLUE");
        }
        else
        {
            currentColor = redColor;
            Debug.Log("Player changed to RED");
        }

        spriteRenderer.color = currentColor;
    }

    public Color GetCurrentColor()
    {
        return currentColor;
    }

    void RotateTowardNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        if (enemies.Length == 0) return;

        GameObject nearestEnemy = null;
        float nearestDistance = detectionRange;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null)
        {
            Vector2 direction = nearestEnemy.transform.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    IEnumerator ShootRoutine()
    {
        while (true)
        {
            if (!GameManager.Instance.isGameOver)
            {
                Shoot();
            }
            yield return new WaitForSeconds(shootInterval);
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, transform.rotation);
        Bullet bulletScript = bullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            bulletScript.SetColor(currentColor);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}