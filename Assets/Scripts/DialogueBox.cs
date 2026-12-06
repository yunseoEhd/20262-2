
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class DialogueBox : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;

    public GameObject choicePanel;
    public TMP_Text choiceText1;
    public TMP_Text choiceText2;

    // 캐릭터 초상화 이미지
    public Image portraitImage;

    public bool isOpen = false;

    public Talk nearTalk;
    public Door nearDoor;

    private Talk current;
    private int index = 0;
    private bool choosing = false;

    // 선택지 방향키 선택
    private int pick = 1;

    // 기본 글자 크기 저장
    private float defaultBodyFontSize;

    void Awake()
    {
        defaultBodyFontSize = bodyText.fontSize;

        // 게임 시작 시 초상화 숨기기
        if (portraitImage != null)
        {
            portraitImage.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) { return; }

        Keyboard kb = Keyboard.current;

        if (kb == null) return;

        if (choosing)
        {
            bool up = kb.upArrowKey.wasPressedThisFrame;
            bool down = kb.downArrowKey.wasPressedThisFrame;

            if (up)
            {
                pick = 1;
                DrawChoices();
            }

            if (down)
            {
                pick = 2;
                DrawChoices();
            }

            if (kb.eKey.wasPressedThisFrame)
            {
                Choose(pick);
            }
        }
        else if (kb.eKey.wasPressedThisFrame)
        {
            if (isOpen)
            {
                Next();
            }
            else if (nearTalk != null)
            {
                Open(nearTalk);
            }
            else if (nearDoor != null)
            {
                nearDoor.Use();
            }
        }
    }

    public void Open(Talk talk)
    {
        current = talk;
        index = 0;
        isOpen = true;

        panel.SetActive(true);

        if (current.itemPanel != null)
        {
            current.itemPanel.SetActive(true);
        }

        ShowLine();
    }

    void ShowLine()
    {
        nameText.text = current.lines[index].speaker;
        bodyText.text = current.lines[index].text;

        bodyText.fontSize = defaultBodyFontSize;

        if (current.lines[index].fontSize > 0)
        {
            bodyText.fontSize = current.lines[index].fontSize;
        }

        // 대사별 캐릭터 초상화 적용
        Sprite face = current.lines[index].portrait;

        if (portraitImage != null)
        {
            portraitImage.sprite = face;
            portraitImage.gameObject.SetActive(face != null);
        }

        bool last = index == current.lines.Length - 1;

        if (last && current.choice1 != "")
        {
            ShowChoices();
        }
    }

    void Next()
    {
        index += 1;

        if (index < current.lines.Length)
        {
            ShowLine();
        }
        else
        {
            Close();
        }
    }

    void ShowChoices()
    {
        choosing = true;
        pick = 1;

        DrawChoices();

        choicePanel.SetActive(true);
    }

    void DrawChoices()
    {
        choiceText1.text = "   " + current.choice1;
        choiceText2.text = "   " + current.choice2;

        if (pick == 1)
        {
            choiceText1.text = "> " + current.choice1;
        }
        else
        {
            choiceText2.text = "> " + current.choice2;
        }
    }

    void Choose(int number)
    {
        Talk chosen = current;

        Close(false);

        if (number == 1)
        {
            chosen.onChoice1.Invoke();
        }
        else
        {
            chosen.onChoice2.Invoke();
        }

        // 선택지 대화 종료 후에도 아이템 획득 처리
        if (chosen != null)
        {
            chosen.OnDialogueFinished();
        }
    }

    // 대화 종료
    void Close(bool notifyTalk = true)
    {
        // 종료되는 대화의 NPC 기억
        Talk finishedTalk = current;

        choosing = false;
        isOpen = false;

        panel.SetActive(false);
        choicePanel.SetActive(false);

        if (current != null && current.itemPanel != null)
        {
            current.itemPanel.SetActive(false);
        }

        // 대화 종료 시 초상화 숨기기
        if (portraitImage != null)
        {
            portraitImage.gameObject.SetActive(false);
        }

        current = null;

        // 대화가 완전히 끝나면 아이템 획득
        if (notifyTalk && finishedTalk != null)
        {
            finishedTalk.OnDialogueFinished();
        }
    }
}
