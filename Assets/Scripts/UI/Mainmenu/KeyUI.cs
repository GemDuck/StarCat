using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class KeyUI : MonoBehaviour
{
    public enum KeyType
    {
        Up, Down, Left, Right, SpecialAction, Confirm, SkipPause
    }

    [Header("원래꺼")]
    public GameObject keyText;

    [Header("입력 안내")]
    public GameObject guideText;

    [Header("변경할 키")]
    public KeyType keyType;

    private CanvasGroup guideCanvasGroup; //투명도 조절
    private Coroutine blink; //깜빡임

    private bool waitingForKey = false; //새로운 키 입력 기다리는지 확인

    private TextMeshProUGUI kkey;



    static KeyUI pending;

    void OnEnable() => RefreshKeyUI();

    public void RefreshKeyUI()
    {
        if (pending == this) pending = null;
        waitingForKey = false;
        guideCanvasGroup = guideText.GetComponent<CanvasGroup>();
        kkey = keyText.GetComponentInChildren<TextMeshProUGUI>(true);
        if (kkey) kkey.text = KeyManager.Label(keyType);
        HideGuideText();
    }

    void Update()
    {
        if (!waitingForKey || Keyboard.current == null) return;
        foreach (var key in Keyboard.current.allKeys)
        {
            if (!key.wasPressedThisFrame) continue;
            if (!KeyManager.Assign(keyType, key.keyCode))
                Debug.Log("Already assigned or reserved: " + key.keyCode);
            RefreshKeyUI();
            break;
        }
    }

    // 버튼 누르면 실행
    public void ShowGuideText()
    {
        if (pending) pending.RefreshKeyUI();
        pending = this;
        keyText.SetActive(false);
        guideText.SetActive(true);

        if (blink != null)
        {
            StopCoroutine(blink);
            
        }

        blink = StartCoroutine(BlinkGuideText());
        waitingForKey = true;
    }

    // 안내 문구를 다시 끌 때 실행
    public void HideGuideText()
    {
        if(blink!=null)
        {
            StopCoroutine(blink);
            blink = null;
        }
        
        
        guideCanvasGroup.alpha = 1f;
        guideText.SetActive(false);
        
        keyText.SetActive(true);
        
    }

    private IEnumerator BlinkGuideText()
    {
        while (true)
        {
            guideCanvasGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(0.9f);

            guideCanvasGroup.alpha = 0.5f;
            yield return new WaitForSecondsRealtime(0.9f);
        }
    }

    private void OnDisable()
    {
        if (pending == this) pending = null;
        waitingForKey = false;

        if (guideCanvasGroup != null)
        {
            HideGuideText();
        }
    }
}
