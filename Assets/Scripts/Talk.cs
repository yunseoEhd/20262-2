
using UnityEngine;

public class Talk : MonoBehaviour
{
    public DialogueLine[] lines;
    public GameObject prompt;
    public DialogueBox dialogueBox;

    // 조사할 때 보여줄 이미지 패널
    public GameObject itemPanel;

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
