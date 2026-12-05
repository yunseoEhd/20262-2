
using UnityEngine;
using UnityEngine.Events;

public class Pickup : MonoBehaviour
{
    public UnityEvent onPick;

    // 대화 후 획득할지 설정
    public bool waitForDialogue = false;

    private bool collected = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !waitForDialogue)
        {
            Collect();
        }
    }

    // 아이템 획득 함수
    public void Collect()
    {
        if (collected) return;

        collected = true;

        onPick.Invoke();
        Destroy(gameObject);
    }
}
