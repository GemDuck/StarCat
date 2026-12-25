using System.Collections;
using UnityEngine;

public class TutoPlayerAnimation : MonoBehaviour
{
    Animator animator;
    void Awake() => animator = GetComponent<Animator>();

    public void Walk(float delta)
    {
        if (delta != 0)
            transform.localScale = new Vector3(delta < 0 ? .3f : -.3f, .3f, 1);
        animator.SetBool("Moving", delta != 0);
    }

    public void TutoEnd() => StartCoroutine(ExitScene());

    IEnumerator ExitScene()
    {
        Walk(0);
        animator.SetBool("End", true);
        yield return new WaitForSeconds(2);
        animator.SetBool("End", false);
        Walk(1);
        Vector3 start = transform.position;
        for (float time = 0; time < 1; time += Time.deltaTime)
        {
            transform.position = start + new Vector3(4, -2, 0) * time;
            yield return null;
        }
        GameFlow.Advance();
    }
}
