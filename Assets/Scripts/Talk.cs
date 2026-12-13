
using UnityEngine;
using UnityEngine.Events;

public class Talk : MonoBehaviour
{
    public DialogueLine[] lines;

    public string choice1;
    public string choice2;

    public UnityEvent onChoice1;
    public UnityEvent onChoice2;

    public UnityEvent onEnd = new UnityEvent();

    public GameObject prompt;
    public DialogueBox dialogueBox;

    public GameObject itemPanel;

    public DialogueLine[] linesAfterExit;
    public DialogueLine[] linesAfterSecondWin;

    [Header("두 번째 승리 후 캐릭터 숨기기")]
    public bool hideAfterSecondWinDialogue = false;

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

    public void ChangeToAfterExitLines()
    {
        if (linesAfterExit != null && linesAfterExit.Length > 0)
        {
            lines = linesAfterExit;
            choice1 = "";
            choice2 = "";
        }
    }

    public void ChangeToAfterSecondWinLines()
    {
        if (linesAfterSecondWin != null && linesAfterSecondWin.Length > 0)
        {
            lines = linesAfterSecondWin;
            choice1 = "";
            choice2 = "";

            Debug.Log(gameObject.name + "의 두 번째 승리 후 대사로 변경되었습니다.");
        }
        else
        {
            Debug.LogWarning(gameObject.name + "의 Lines After Second Win이 비어 있습니다.");
        }
    }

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

    public void OnDialogueFinished()
    {
        Pickup pickup = GetComponent<Pickup>();

        if (pickup != null && pickup.waitForDialogue)
        {
            pickup.Collect();
        }

        if (hideAfterSecondWinDialogue)
        {
            hideAfterSecondWinDialogue = false;

            SpriteRenderer sr = GetComponent<SpriteRenderer>();

            if (sr != null)
                sr.enabled = false;

            Enemy enemyMovement = GetComponent<Enemy>();

            if (enemyMovement != null)
                enemyMovement.enabled = false;

            Battle battle = GetComponent<Battle>();

            if (battle != null)
                battle.battleCleared = true;

            Collider2D[] colliders = GetComponents<Collider2D>();

            foreach (Collider2D col in colliders)
                col.enabled = false;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }

            if (prompt != null)
                prompt.SetActive(false);

            if (dialogueBox != null &&
                dialogueBox.nearTalk == this)
            {
                dialogueBox.nearTalk = null;
            }
        }

        // 대화가 완전히 끝나면 On End 이벤트 실행
        onEnd.Invoke();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (prompt != null)
                prompt.SetActive(true);

            if (dialogueBox != null)
                dialogueBox.nearTalk = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (prompt != null)
                prompt.SetActive(false);

            if (dialogueBox != null &&
                dialogueBox.nearTalk == this)
            {
                dialogueBox.nearTalk = null;
            }
        }
    }
}
