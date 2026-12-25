using UnityEngine;
using K = KeyUI.KeyType;

public class TutoCameraMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float minX = -4f, maxX = 35f;
    public Transform background;
    [Range(0, 1)] public float parallaxEffect = .5f;
    TutoPlayerAnimation cat;
    float velocity;
    bool ending;

    void Start() => cat = GetComponentInChildren<TutoPlayerAnimation>();

    void Update()
    {
        if (GameFlow.Loading) return;
        if (KeyManager.Pressed(K.Confirm) || GameFlow.Skip)
        {
            GameFlow.Advance();
            return;
        }
        if (ending) return;
        float h = KeyManager.Movement.x;
        velocity = Mathf.MoveTowards(velocity, h * moveSpeed, moveSpeed * 10f * Time.deltaTime);
        Vector3 pos = transform.position;
        float x = Mathf.Clamp(pos.x + velocity * Time.deltaTime, minX, maxX);
        float delta = x - pos.x;
        transform.position = new Vector3(x, pos.y, pos.z);
        if (background) background.position += Vector3.right * (delta * parallaxEffect);
        if (cat) cat.Walk(delta);
        if (x < maxX) return;
        ending = true;
        if (cat) cat.TutoEnd();
        else GameFlow.Advance();
    }

    void OnGUI()
    {
        if (ending) return;
        float progress = Mathf.InverseLerp(minX, maxX, transform.position.x);
        string tip = progress < .35f ? $"오른쪽으로 걸어가세요   ·   ← → 또는 {KeyManager.Label(K.Left)} / {KeyManager.Label(K.Right)}"
            : progress < .7f ? "1단계   ·   물고기와 파도를 피해 3분 동안 버티세요"
            : "2단계   ·   새와 밤송이를 피하고 떨어지는 열매를 모두 받으세요";
        GameFlow.Hint(tip + "      " + KeyManager.Label(K.Confirm) + "  건너뛰기");
    }
}
