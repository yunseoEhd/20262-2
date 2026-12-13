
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
    public UnityEvent onFirstWin;
    public BattleScreen screen;

    private float restTimer = 0f;

    public bool battleCleared = false;
    public bool battleOnlyAfterTalk = false;

    [Header("여학생 C 2차 전투 설정")]
    public Sprite secondFormSprite;
    public Sprite secondFormBattlePicture;
    public int secondFormHp = 20;
    public int secondFormAttack = 5;

    [HideInInspector]
    public bool waitingForSecondBattle = false;

    [HideInInspector]
    public bool secondBattleStarted = false;

    [HideInInspector]
    public bool secondFormActive = false;

    // 두 번째 전투 열쇠 중복 지급 방지
    [HideInInspector]
    public bool secondBattleKeyGranted = false;

    void Update()
    {
        restTimer -= Time.deltaTime;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (battleCleared)
            return;

        bool isPlayer = collision.gameObject.CompareTag("Player");

        if (!isPlayer || restTimer > 0f || screen == null || screen.inBattle)
            return;

        if (battleOnlyAfterTalk)
            return;

        Enemy enemyMovement = GetComponent<Enemy>();

        if (enemyMovement != null && !enemyMovement.CanStartBattle)
            return;

        screen.StartBattle(this);
    }

    public void Fight()
    {
        if (battleCleared)
            return;

        Enemy enemyMovement = GetComponent<Enemy>();

        if (enemyMovement != null && !enemyMovement.CanStartBattle)
            return;

        screen.StartBattle(this);
    }

    public void StartBattleImmediately()
    {
        if (battleCleared || screen == null)
            return;

        if (screen.inBattle)
            return;

        screen.StartBattle(this);
    }

    public void ReviveForSecondBattle()
    {
        if (secondBattleStarted || !waitingForSecondBattle)
            return;

        secondBattleStarted = true;
        waitingForSecondBattle = false;
        secondFormActive = true;

        hp = secondFormHp;
        attack = secondFormAttack;

        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>(true);

        if (sr != null && secondFormSprite != null)
        {
            sr.sprite = secondFormSprite;
            sr.enabled = true;
        }

        Enemy enemyMovement = GetComponent<Enemy>();

        if (enemyMovement != null)
            enemyMovement.enabled = true;

        Collider2D[] colliders = GetComponents<Collider2D>();

        foreach (Collider2D col in colliders)
            col.enabled = true;

        Rigidbody2D enemyRb = GetComponent<Rigidbody2D>();

        if (enemyRb != null)
        {
            enemyRb.simulated = true;
            enemyRb.linearVelocity = Vector2.zero;
        }

        battleCleared = false;

        StartBattleImmediately();
    }

    public void Rest()
    {
        restTimer = 2f;
    }
}
