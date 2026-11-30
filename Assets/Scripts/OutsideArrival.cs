
using UnityEngine;

public class OutsideArrival : MonoBehaviour
{
    public Talk arrivalTalk;

    private bool triggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (triggered) return;

        Inventory inventory = other.GetComponent<Inventory>();

        if (inventory != null)
        {
            triggered = true;

            // 열쇠 개수와 화면 숫자 초기화
            inventory.ResetKeys();

            // 바깥 도착 대사 자동 실행
            if (arrivalTalk != null)
            {
                arrivalTalk.Say();
            }
        }
    }
}
