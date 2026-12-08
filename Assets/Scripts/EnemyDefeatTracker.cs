
using UnityEngine;

public class EnemyDefeatTracker : MonoBehaviour
{
    // 실제 NPC의 Talk
    public Talk targetTalk;

    // 변경 후 대사를 보관하는 Talk
    public Talk afterDefeatTalk;

    private int defeatedCount = 0;

    public void RegisterDefeat()
    {
        defeatedCount++;

        Debug.Log("처치한 적: " + defeatedCount);

        if (defeatedCount == 3)
        {
            if (targetTalk == null || afterDefeatTalk == null)
            {
                Debug.LogError("Target Talk 또는 After Defeat Talk가 연결되지 않았습니다.");
                return;
            }

            targetTalk.ChangeTo(afterDefeatTalk);

            Debug.Log("급식 몹 1의 대사가 변경됨!");
        }
    }
}
