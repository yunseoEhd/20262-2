
using UnityEngine;
using UnityEngine.Events;

public class Battle : MonoBehaviour
{
    public string enemyName = "도적";
    public string startText = "도적이 길을 막았다!";
    public Sprite picture;
    public int hp = 5;
    public int attack = 2;

    public UnityEvent onWin;
    public BattleScreen screen;

    private float restTimer = 0f;

    // 전투에서 패배하지 않고 승리했는지 확인
    public bool battleCleared = false;

    void Update()
    {
        restTimer -= Time.deltaTime;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (battleCleared)
        {
            return;
        }

        bool isPlayer = collision.gameObject.CompareTag("Player");

        if (!isPlayer || restTimer > 0f || screen.inBattle)
        {
            return;
        }

        // 선생님은 접촉만으로 전투하지 않음
        if (enemyName == "선생님")
        {
            return;
        }

        Enemy enemyMovement = GetComponent<Enemy>();

        if (enemyMovement != null && !enemyMovement.CanStartBattle)
        {
            return;
        }

        screen.StartBattle(this);
    }

    public void Fight()
    {
        if (battleCleared)
        {
            return;
        }

        Enemy enemyMovement = GetComponent<Enemy>();

        if (enemyMovement != null && !enemyMovement.CanStartBattle)
        {
            return;
        }

        screen.StartBattle(this);
    }

    public void StartBattleImmediately()
    {
        if (battleCleared)
        {
            return;
        }

        if (screen == null)
        {
            Debug.LogWarning(enemyName + "의 BattleScreen이 연결되지 않았습니다.");
            return;
        }

        if (screen.inBattle)
        {
            return;
        }

        screen.StartBattle(this);
    }

    public void Rest()
    {
        restTimer = 2f;
    }
}
