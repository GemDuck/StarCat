using UnityEngine;
using System.Collections;

public class TutoPlayerAnimation : MonoBehaviour
{
    private Animator animator;

    private bool isEnd = false;

    [Header("연잎 타는 이동속도 설정")]
    float moveSpeed = 2f;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");

        if (!isEnd)
        {
            // 1. 좌우 반전
            if (h < 0)
            {
                transform.localScale = new Vector3(0.3f, 0.3f, 1);  // 왼쪽 바라보기
            }
            else if (h > 0)
            {
                transform.localScale = new Vector3(-0.3f, 0.3f, 1); // 오른쪽 바라보기
            }

            // 2. 애니메이션 제어
            bool isMoving = h != 0;
            if (animator != null)
            {
                animator.SetBool("Moving", isMoving);
            }
        }
        

        if (isEnd)
        {
            transform.position += new Vector3(2,-1,0)*moveSpeed*Time.deltaTime;
            animator.SetBool("End", false);
            animator.SetBool("Moving", true);
            StartCoroutine(Finished());
            
            
        }

    }
    void TutoEnd()
    {
        animator.SetBool("End", true);
        StartCoroutine(End());
    }
    
    IEnumerator End()
    {
        yield return new WaitForSeconds(2.0f);
        isEnd = true;
        Debug.Log("Start walk");
    }

    IEnumerator Finished()
    {
        yield return new WaitForSeconds(1.0f);
        isEnd = false;
        animator.SetBool("Moving", false);
    }
}
