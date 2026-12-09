
using UnityEngine;

public class Door : MonoBehaviour
{
    public Transform target;
    public GameObject prompt;
    public DialogueBox dialogueBox;
    public int needKeys = 0;
    public Talk lockedTalk;

    private Transform player;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        player = other.transform;

        if (prompt != null)
        {
            prompt.SetActive(true);
        }

        if (dialogueBox != null)
        {
            dialogueBox.nearDoor = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (prompt != null)
        {
            prompt.SetActive(false);
        }

        if (dialogueBox != null && dialogueBox.nearDoor == this)
        {
            dialogueBox.nearDoor = null;
        }

        player = null;
    }

    public void Use()
    {
        if (player == null)
        {
            return;
        }

        Inventory inventory = player.GetComponent<Inventory>();

        if (inventory == null)
        {
            Debug.LogWarning("Player에 Inventory가 없습니다.");
            return;
        }

        if (inventory.keys >= needKeys)
        {
            if (target == null)
            {
                Debug.LogWarning("Door의 Target이 연결되지 않았습니다.");
                return;
            }

            player.position = target.position;
        }
        else
        {
            if (lockedTalk != null)
            {
                lockedTalk.Say();
            }
        }
    }
}
