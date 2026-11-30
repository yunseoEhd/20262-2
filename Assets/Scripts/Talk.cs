
using UnityEngine;
using UnityEngine.Events;

public class Talk : MonoBehaviour
{
    public DialogueLine[] lines;

    public string choice1;
    public string choice2;

    public UnityEvent onChoice1;
    public UnityEvent onChoice2;

    public GameObject prompt;
    public DialogueBox dialogueBox;

    // 조사할 때 보여줄 이미지 패널
    public GameObject itemPanel;

    // 출구가 열린 후 사용할 대사
    public DialogueLine[] linesAfterExit;

    // 출구가 열린 후 대사와 선택지 변경
    public void ChangeToAfterExitLines()
    {
        if (linesAfterExit != null && linesAfterExit.Length > 0)
        {
            // 새로운 대사로 변경
            lines = linesAfterExit;

            // 기존 선택지 제거
            choice1 = "";
            choice2 = "";
        }
    }

    public void Say()
    {
        dialogueBox.Open(this);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(true);
            dialogueBox.nearTalk = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(false);

            if (dialogueBox.nearTalk == this)
            {
                dialogueBox.nearTalk = null;
            }
        }
    }
}
