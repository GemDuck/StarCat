using UnityEngine;
using UnityEngine.EventSystems;

public class Stage2PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Vector2 moveInput;
    private Vector2 movedir;

    public Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        moveInput = new Vector2(h, v).normalized;

        movedir = moveInput * moveSpeed * Time.deltaTime;

        transform.Translate(movedir);

        if (movedir.x < 0)
        {
            transform.localScale = new Vector3(0.3f, 0.3f, 1);
        }
        else
        {
            transform.localScale = new Vector3(-0.3f, 0.3f, 1);
        }

        
        float clampedX = Mathf.Clamp(transform.position.x, -3.35f, 3.35f);
        float clampedY = Mathf.Clamp(transform.position.y, -2.39f, 4.5f);
        transform.position = new Vector2(clampedX, clampedY);

        bool isMoving = moveInput.sqrMagnitude > 0; 

        if (isMoving)
        {
            animator.SetBool("isMoving", true);
            
        }
        else
        {
            animator.SetBool("isMoving", false);
        }
        
    }
    
}
