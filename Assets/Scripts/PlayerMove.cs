using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMove: MonoBehaviour
{
    public float moveSpeed = 5f;
    private Vector2 moveInput;

    public static bool isGameOver = false; 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (!isGameOver)
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");

            moveInput = new Vector2(h, v).normalized;

            transform.Translate(moveInput * moveSpeed * Time.deltaTime);

            // 화면 밖 제한
            float clampedX = Mathf.Clamp(transform.position.x, -8.5f, 8.5f);
            float clampedY = Mathf.Clamp(transform.position.y, -4.5f, 4.5f);
            transform.position = new Vector2(clampedX, clampedY);
        }
        if (isGameOver)
        {
            
            moveInput = new Vector2(-1, 0).normalized;
            transform.Translate(moveInput * moveSpeed * Time.deltaTime);
        }


    }
}
