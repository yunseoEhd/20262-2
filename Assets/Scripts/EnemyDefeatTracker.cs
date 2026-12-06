
using UnityEngine;

public class EnemyDefeatTracker : MonoBehaviour
{
    public Talk targetTalk;

    private int defeatedCount = 0;

    public void RegisterDefeat()
    {
        defeatedCount++;

        Debug.Log("처치한 적: " + defeatedCount);

        if (defeatedCount >= 3)
        {
            targetTalk.ChangeToAfterExitLines();
            Debug.Log("급식 몹 1의 대사가 변경됨!");
        }
    }
}