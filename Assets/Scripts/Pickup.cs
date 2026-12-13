
using UnityEngine;
using UnityEngine.Events;

public class Pickup : MonoBehaviour
{
    public UnityEvent onPick;

    [Header("아이템 획득 효과음")]
    public AudioSource pickupAudioSource;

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

        // 획득 효과음 재생
        if (pickupAudioSource != null)
            pickupAudioSource.Play();

        onPick.Invoke();
        Destroy(gameObject);
    }
}
