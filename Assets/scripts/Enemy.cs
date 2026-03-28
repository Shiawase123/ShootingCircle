using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    private Color enemyColor;
    private SpriteRenderer spriteRenderer;
    private Transform player;

    // Define red and blue colors
    private Color redColor = Color.red;
    private Color blueColor = Color.blue;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        SetRandomColor();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player != null)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            transform.Translate(direction * moveSpeed * Time.deltaTime);
        }
    }

    void SetRandomColor()
    {
        int randomColor = Random.Range(0, 2);

        if (randomColor == 0)
        {
            enemyColor = redColor;
            Debug.Log("Enemy spawned as RED");
        }
        else
        {
            enemyColor = blueColor;
            Debug.Log("Enemy spawned as BLUE");
        }

        spriteRenderer.color = enemyColor;
    }

    public Color GetColor()
    {
        return enemyColor;
    }

    public void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Enemy reached player! GAME OVER!");
            GameManager.Instance.GameOver();
        }
    }
}