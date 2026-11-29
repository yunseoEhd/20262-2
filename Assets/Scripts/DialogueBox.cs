
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class DialogueBox : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;

    public bool isOpen = false;
    public Talk nearTalk;

    private DialogueLine[] lines;
    private Talk currentTalk;
    private int index = 0;

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (isOpen)
            {
                Next();
            }
            else if (nearTalk != null)
            {
                Show(nearTalk);
            }
        }
    }

    public void Show(Talk talk)
    {
        currentTalk = talk;
        lines = talk.lines;
        index = 0;
        isOpen = true;

        panel.SetActive(true);

        // 해당 오브젝트의 아이템 이미지 표시
        if (currentTalk.itemPanel != null)
        {
            currentTalk.itemPanel.SetActive(true);
        }

        ShowLine();
    }

    void ShowLine()
    {
        nameText.text = lines[index].speaker;
        bodyText.text = lines[index].text;
    }

    void Next()
    {
        index += 1;

        if (index < lines.Length)
        {
            ShowLine();
        }
        else
        {
            // 대화 종료
            isOpen = false;
            panel.SetActive(false);

            // 아이템 이미지도 함께 숨기기
            if (currentTalk != null &&
                currentTalk.itemPanel != null)
            {
                currentTalk.itemPanel.SetActive(false);
            }

            currentTalk = null;
        }
    }
}
