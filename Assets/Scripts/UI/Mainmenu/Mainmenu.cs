using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Mainmenu : MonoBehaviour
{

    public GameObject chapterPanel;
    public TextMeshProUGUI[] chapterTexts;

    public Button startButton, continueButton;
    public int selectChapter = 1;
    public int unlockChapter = 1; //현재 열린 챕터 저장

    public GameObject optionPanel;

    void Start()
    {
        Time.timeScale = 1f;
        unlockChapter = StageProgress.Available;
        startButton.onClick.AddListener(ClickStart);
        continueButton.onClick.AddListener(ClickContinue);
        continueButton.interactable = StageProgress.HasSave;
        chapterPanel.SetActive(false);
        optionPanel.SetActive(false);
        RefreshChapterLabels();
    }

    public void ClickStart() => GameFlow.Load(GameFlow.Intro);
    public void ClickContinue() => StageProgress.Play(StageProgress.Available);

    public void ClickOption()
    {
        chapterPanel.SetActive(false);
        optionPanel.SetActive(true);
    }


    public void ClickChapter1() { SelectChapter(1); }
    public void ClickChapter2() { SelectChapter(2); }
    public void ClickChapter3() { SelectChapter(3); }
    public void ClickChapter4() { SelectChapter(4); }
    public void ClickChapter5() { SelectChapter(5); }

    public void SelectChapter(int chapterNumber)
    {
        if(chapterNumber > unlockChapter)
        {
            return;
        }

        selectChapter = chapterNumber;
        RefreshChapterLabels();
        StageProgress.Play(chapterNumber);
    }

    void RefreshChapterLabels()
    {
        for(int i = 0; i < chapterTexts.Length; i++)
        {
            int chapterNumber = i + 1;
            if (chapterNumber > 2) { chapterTexts[i].gameObject.SetActive(false); continue; }
            chapterTexts[i].alpha = chapterNumber > unlockChapter ? 0.3f : 1f;
        }
    }
}
