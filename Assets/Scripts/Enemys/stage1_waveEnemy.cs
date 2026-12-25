using UnityEngine;

public class stage1_waveEnemy : MonoBehaviour
{

    public float speed = 3f;
    public Vector2 moveDirection;

    void Start()
    {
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
