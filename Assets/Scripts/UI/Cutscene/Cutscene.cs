using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

[System.Serializable]
public class CutsceneSound
{
    public AudioClip[] sounds;

    [Range(0f, 1f)]
    public float[] volumes;
}

public class Cutscene : MonoBehaviour
{
    public Image cutsceneImage;
    public Sprite[] cutsceneSprites;

    [Header("자동으로 넘어갈 시간")]
    public float nTime = 5f;

    [Header("BGM")]
    public AudioSource audioSource;
    public AudioClip firstBGM;

    [Header("두 번째 BGM 사용")]
    public bool useSecondBGM = false;
    public AudioClip secondBGM;

    [Header("두 번째 BGM 시작 이미지 번호")]
    public int secondBGMStartIndex = 6;

    [Header("컷신 효과음")]
    public AudioSource sfxAudioSource;
    public CutsceneSound[] cutsceneSounds;

    [Header("중간 페이드 사용")]
    public bool useMiddleFade = false;

    [Header("중간 페이드 시작 이미지 번호")]
    public int middleFadeIndex = 6;

    [Header("중간 페이드 이미지")]
    public Image fadeImage;

    [Header("중간 페이드 시간")]
    public float fadeTime = 1f;

    private int currentIndex = 0;
    private float timer = 0f;
    private bool secondBGMPlayed = false;
    private bool isFading = false;

    private void Start()
    {
        if (!cutsceneImage) { EndEnd(); return; }
        var scaler = cutsceneImage.GetComponentInParent<CanvasScaler>();
        if (scaler)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }
        cutsceneImage.preserveAspect = true;
        var rect = cutsceneImage.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        if (fadeImage != null)
        {
            Color fadeColor = fadeImage.color;
            fadeColor.a = 0f;
            fadeImage.color = fadeColor;

            fadeImage.raycastTarget = false;
        }

        PlayFirstBGM();
        ShowCurrentImage();
    }

    private void Update()
    {
        if (GameFlow.Loading) return;
        if (GameFlow.Skip) { EndEnd(); return; }
        if (isFading) return;
        timer += Time.deltaTime;

        if ((timer > .12f && (GameFlow.Confirm || Mouse.current?.leftButton.wasPressedThisFrame == true)) || timer >= nTime)
        {
            NextImage();
        }
    }

    private void ShowCurrentImage()
    {
        if (cutsceneSprites == null || cutsceneSprites.Length == 0)
        {
            Debug.LogWarning("컷신 이미지가 없습니다.");
            EndEnd();
            return;
        }

        cutsceneImage.sprite = cutsceneSprites[currentIndex];

        timer = 0f;

        PlayCutsceneSound();

        if (useSecondBGM &&
            !secondBGMPlayed &&
            currentIndex >= secondBGMStartIndex)
        {
            PlaySecondBGM();
        }
    }

    private void NextImage()
    {
        int nextIndex = currentIndex + 1;

        if (nextIndex >= cutsceneSprites.Length)
        {
            EndEnd();
            return;
        }

        if (useMiddleFade &&
            nextIndex == middleFadeIndex &&
            fadeImage != null)
        {
            StartCoroutine(MiddleFadeRoutine());
            return;
        }

        currentIndex++;
        ShowCurrentImage();
    }

    private IEnumerator MiddleFadeRoutine()
    {
        isFading = true;

        Color fadeColor = fadeImage.color;

        // 화면을 천천히 검게 만들기
        float elapsedTime = 0f;

        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;

            fadeColor.a = Mathf.Lerp(0f, 1f, elapsedTime / fadeTime);
            fadeImage.color = fadeColor;

            yield return null;
        }

        fadeColor.a = 1f;
        fadeImage.color = fadeColor;

        // 완전히 검어진 상태에서 다음 컷신 이미지로 변경
        currentIndex++;
        ShowCurrentImage();

        // 다시 화면이 보이도록 페이드
        elapsedTime = 0f;

        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;

            fadeColor.a = Mathf.Lerp(1f, 0f, elapsedTime / fadeTime);
            fadeImage.color = fadeColor;

            yield return null;
        }

        fadeColor.a = 0f;
        fadeImage.color = fadeColor;

        isFading = false;
    }

    private void PlayFirstBGM()
    {
        if (audioSource == null || firstBGM == null)
            return;

        audioSource.Stop();
        audioSource.clip = firstBGM;
        audioSource.loop = true;
        audioSource.Play();
    }

    private void PlaySecondBGM()
    {
        if (audioSource == null || secondBGM == null)
            return;

        secondBGMPlayed = true;

        audioSource.Stop();
        audioSource.clip = secondBGM;
        audioSource.loop = true;
        audioSource.Play();
    }

    private void PlayCutsceneSound()
    {
        if (sfxAudioSource == null)
            return;

        if (cutsceneSounds == null)
            return;

        if (currentIndex >= cutsceneSounds.Length)
            return;

        if (cutsceneSounds[currentIndex] == null)
            return;

        if (cutsceneSounds[currentIndex].sounds == null)
            return;

        for (int i = 0; i < cutsceneSounds[currentIndex].sounds.Length; i++)
        {
            AudioClip sound = cutsceneSounds[currentIndex].sounds[i];

            if (sound != null)
            {
                float volume = 1f;

                if (cutsceneSounds[currentIndex].volumes != null &&
                    i < cutsceneSounds[currentIndex].volumes.Length)
                {
                    volume = cutsceneSounds[currentIndex].volumes[i];
                }

                var settings = SettingManager.Instance;
                string clipName = sound.name.ToLowerInvariant();
                bool ambient = clipName.StartsWith("rainforest") || clipName.StartsWith("wind") ||
                    clipName.Contains("chipping") || clipName.Contains("rustling");
                if (settings && !(ambient ? settings.AmbientEnabled : settings.EffectsEnabled)) continue;
                sfxAudioSource.PlayOneShot(sound, volume);
            }
        }
    }

    private void EndEnd()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }

        if (sfxAudioSource != null)
        {
            sfxAudioSource.Stop();
        }

        StopAllCoroutines();
        enabled = false;
        GameFlow.Advance();
    }
}
