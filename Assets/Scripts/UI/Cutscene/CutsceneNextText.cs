using UnityEngine;
using TMPro;

public class CutsceneNextText : MonoBehaviour
{
    void Start()
    {
        var label = GetComponent<TextMeshProUGUI>();
        label.text = KeyManager.Label(KeyUI.KeyType.SpecialAction) + "  >>";
        label.enableAutoSizing = true;
        label.fontSizeMin = 14;
        label.fontSizeMax = 36;
        var rect = label.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1, 0);
        rect.anchoredPosition = new Vector2(-36, 20);
        label.raycastTarget = false;
    }
}
