
using UnityEngine;

public class Exit : MonoBehaviour
{
    public DialogueBox dialogueBox;
    public Talk exitTalk;

    public int needKeys = 2;
    public Talk aTalk;

    private bool triggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (triggered) return;

        Inventory inventory = other.GetComponent<Inventory>();

        if (inventory != null && inventory.keys >= needKeys)
        {
            // 출구 대사는 한 번만 실행
            triggered = true;

            // A의 대사를 출구 개방 이후 대사로 변경
            if (aTalk != null)
            {
                aTalk.ChangeToAfterExitLines();
            }

            // 출구 대화 자동 실행
            if (exitTalk != null)
            {
                exitTalk.Say();
            }
        }
    }

    // OnTriggerExit2D에서 triggered를 false로 바꾸지 않음
}
