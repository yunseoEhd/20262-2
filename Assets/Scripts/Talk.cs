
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
            lines = linesAfterExit;

            choice1 = "";
            choice2 = "";
        }
    }

    public void Say()
    {
        dialogueBox.Open(this);
    }

    // 대화가 끝났을 때 호출
    public void OnDialogueFinished()
    {
        Pickup pickup = GetComponent<Pickup>();

        if (pickup != null && pickup.waitForDialogue)
        {
            pickup.Collect();
        }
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
