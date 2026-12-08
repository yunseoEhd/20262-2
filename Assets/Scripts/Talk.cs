
using UnityEngine;
using UnityEngine.Events;

public class Talk : MonoBehaviour
{
    public DialogueLine[] lines;

    public string choice1;
    public string choice2;

    public UnityEvent onChoice1;
    public UnityEvent onChoice2;

    // 대화가 끝났을 때 실행하는 이벤트
    public UnityEvent onEnd = new UnityEvent();

    public GameObject prompt;
    public DialogueBox dialogueBox;

    // 조사할 때 보여줄 이미지 패널
    public GameObject itemPanel;

    // 기존 출구 대사 변경 기능 유지
    public DialogueLine[] linesAfterExit;

    // 교수님 방식: 다른 Talk의 대사와 선택지를 가져오기
    public void ChangeTo(Talk next)
    {
        if (next == null)
        {
            Debug.LogWarning("변경할 Talk가 연결되지 않았습니다.");
            return;
        }

        lines = next.lines;

        choice1 = next.choice1;
        choice2 = next.choice2;

        onChoice1 = next.onChoice1;
        onChoice2 = next.onChoice2;

        onEnd = next.onEnd;

        Debug.Log(gameObject.name + "의 대사가 변경되었습니다.");
    }

    // 기존 출구 대사 변경 기능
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
