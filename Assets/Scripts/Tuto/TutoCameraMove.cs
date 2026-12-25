using UnityEngine;

public class TutoCameraMove: MonoBehaviour
{
    [Header("이동 속도 설정")]
    public float moveSpeed = 5f;

    [Header("이동 범위 제한 (Clamped X)")]
    public float minX = -4f;
    public float maxX = 35f;

    [Header("배경 오브젝트 연결")]
    public Transform background;        
    [Range(0f, 1f)]
    public float parallaxEffect = 0.5f; 

    private Vector3 lastCameraPosition;
    private bool isEnd = false;

    void Start()
    {
        lastCameraPosition = transform.position;
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");

        Vector3 newPos = transform.position + new Vector3(h * moveSpeed * Time.deltaTime, 0, 0);

        newPos.x = Mathf.Clamp(newPos.x, minX, maxX);
        transform.position = newPos;

        if (background != null)
        {
            float deltaX = transform.position.x - lastCameraPosition.x;
            background.position += new Vector3(deltaX * parallaxEffect, 0, 0);
        }

        lastCameraPosition = transform.position;

        if (transform.position.x == maxX && !isEnd)
        {
            Debug.Log("Tutorial End");
            BroadcastMessage("TutoEnd");
            isEnd = true;
        }
    }
}
