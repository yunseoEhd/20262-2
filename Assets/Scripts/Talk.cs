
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

    // 대화 시작
    public void Say()
    {
        if (dialogueBox != null)
        {
            dialogueBox.Open(this);
        }
        else
        {
            Debug.LogWarning(gameObject.name + "의 Dialogue Box가 연결되지 않았습니다.");
        }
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

    // 플레이어가 대화 범위에 들어왔을 때
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (prompt != null)
            {
                prompt.SetActive(true);
            }

            if (dialogueBox != null)
            {
                dialogueBox.nearTalk = this;
            }
        }
    }

    // 플레이어가 대화 범위에서 나갔을 때
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (prompt != null)
            {
                prompt.SetActive(false);
            }

            if (dialogueBox != null && dialogueBox.nearTalk == this)
            {
                dialogueBox.nearTalk = null;
            }
        }
    }
}
