using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    private Color bulletColor;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }
        if (spriteRenderer.sprite == null)
        {
            spriteRenderer.sprite = CreateDefaultSprite();
        }
    }

    void Start()
    {
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    public void SetColor(Color color)
    {
        bulletColor = color;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = color;
            Debug.Log("Bullet color set to: " + (color == Color.red ? "RED" : "BLUE"));
        }
        else
        {
            Debug.LogError("No SpriteRenderer found on bullet!");
        }
    }

    public Color GetColor()
    {
        return bulletColor;
    }

    private Sprite CreateDefaultSprite()
    {
        Texture2D texture = new Texture2D(32, 32);
        Color[] colors = new Color[32 * 32];

        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = Color.white;
        }

        texture.SetPixels(colors);
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();

            if (enemy != null)
            {
                Debug.Log("Bullet hit enemy - Bullet: " + (bulletColor == Color.red ? "RED" : "BLUE") +
                          " Enemy: " + (enemy.GetColor() == Color.red ? "RED" : "BLUE"));

                if (enemy.GetColor() == bulletColor)
                {
                    Debug.Log("COLORS MATCH! +10 points!");
                    Destroy(gameObject);
                    enemy.DestroyEnemy();
                    GameManager.Instance.AddScore(10);
                }
                else
                {
                    Debug.Log("COLORS DON'T MATCH! Bullet destroyed!");
                    Destroy(gameObject);
                }
            }
        }
    }
}