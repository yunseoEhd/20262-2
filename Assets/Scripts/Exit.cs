
using UnityEngine;

public class Exit : MonoBehaviour
{
    public DialogueBox dialogueBox;
    public Talk exitTalk;

    // Stage1은 열쇠 2개 필요
    public int needKeys = 2;

    public Talk aTalk;
    public Talk lockedTalk;

    private bool triggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (triggered)
            return;

        Inventory inventory = other.GetComponent<Inventory>();

        if (inventory == null)
        {
            Debug.LogWarning("Player에 Inventory가 없습니다.");
            return;
        }

        // 열쇠가 부족하면 잠김 대화
        if (inventory.keys < needKeys)
        {
            if (lockedTalk != null)
                lockedTalk.Say();

            return;
        }

        // 열쇠가 충분하면 출구 개방
        triggered = true;

        if (aTalk != null)
            aTalk.ChangeToAfterExitLines();

        if (exitTalk != null)
            exitTalk.Say();
    }
}
