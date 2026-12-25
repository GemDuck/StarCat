using UnityEngine;
using UnityEngine.EventSystems;

public class stage1_bubbleEnemy : MonoBehaviour
{
    public float speed = 3f; 
    public Vector2 moveDirection;

    public Sprite[] bubbles = new Sprite[6];

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = bubbles[Random.Range(0, bubbles.Length)];

    }

    void Update()
    {
        transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
    

}
