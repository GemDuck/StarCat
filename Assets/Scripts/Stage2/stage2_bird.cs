using UnityEngine;

public class stage2_bird : MonoBehaviour
{

    public float speed = 5f;
    private Vector2 moveDirection = Vector2.zero;
    private bool isDirectionSet = false;

    public void SetDirection(Vector2 dir)
    {
        moveDirection = dir;
        isDirectionSet = true;

        if (dir.x > 0)
        {
            transform.localScale = new Vector3(-0.15f, 0.15f, 1);
        }
    }

    void Update()
    {
        if (isDirectionSet)
        {
            transform.Translate(moveDirection * speed * Time.deltaTime);
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }

}
