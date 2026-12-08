
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class BattleScreen : MonoBehaviour
{
    public GameObject panel;
    public Image enemyImage;
    public TMP_Text enemyText;
    public TMP_Text messageText;
    public TMP_Text[] menuTexts;
    public BattleAction[] actions;
    public PlayerStats playerStats;
    public int potionHeal = 5;
    public bool inBattle = false;

    private Battle enemy;
    private int enemyHp;
    private int cursor = 0, startFrame = 0;

    public void StartBattle(Battle target)
    {
        // 이미 처치한 적은 전투 시작 불가
        if (target.battleCleared)
        {
            return;
        }

        enemy = target;
        enemyHp = enemy.hp;
        enemyImage.sprite = enemy.picture;

        cursor = 0;
        startFrame = Time.frameCount;

        inBattle = true;
        Time.timeScale = 0f;

        panel.SetActive(true);
        messageText.text = enemy.startText;
    }

    void LateUpdate()
    {
        if (inBattle && Time.frameCount > startFrame)
        {
            Keyboard kb = Keyboard.current;

            if (kb == null) return;

            bool up = kb.upArrowKey.wasPressedThisFrame;
            bool down = kb.downArrowKey.wasPressedThisFrame;

            if (up && cursor > 0) { cursor -= 1; }
            if (down && cursor < actions.Length - 1) { cursor += 1; }

            Draw();

            if (kb.eKey.wasPressedThisFrame)
            {
                actions[cursor].onSelect.Invoke();
            }
        }
    }

    void Draw()
    {
        enemyText.text = enemy.enemyName + "  체력 " + enemyHp;

        for (int i = 0; i < menuTexts.Length; i++)
        {
            string mark = "   ";

            if (i == cursor) { mark = "> "; }

            if (i < actions.Length)
            {
                menuTexts[i].text = mark + actions[i].text;
            }
            else
            {
                menuTexts[i].text = "";
            }
        }
    }

    public void Attack()
    {
        enemyHp -= GameData.attack;

        if (enemyHp <= 0)
        {
            Battle defeatedEnemy = enemy;

            // 전투 종료 및 시간 재개
            End();

            // 승리 이벤트 실행
            defeatedEnemy.onWin.Invoke();

            // 선생님 전용 처리
            if (defeatedEnemy.enemyName == "선생님")
            {
                Talk teacherTalk = defeatedEnemy.GetComponent<Talk>();

                if (teacherTalk != null)
                {
                    // 전투 승리 후 대사로 변경
                    teacherTalk.ChangeToAfterExitLines();
                }

                // 선생님 전투 완료 표시
                defeatedEnemy.battleCleared = true;

                // 선생님 캐릭터와 대화 기능은 유지
                // Battle 컴포넌트만 비활성화
                defeatedEnemy.enabled = false;
            }
            else
            {
                // 기존 적들의 처리 유지 (Stage2 포함)

                Enemy enemyMovement =
                    defeatedEnemy.GetComponent<Enemy>();

                if (enemyMovement != null)
                {
                    enemyMovement.enabled = false;
                }

                Collider2D enemyCollider =
                    defeatedEnemy.GetComponent<Collider2D>();

                if (enemyCollider != null)
                {
                    enemyCollider.enabled = false;
                }

                SpriteRenderer enemySprite =
                    defeatedEnemy.GetComponent<SpriteRenderer>();

                if (enemySprite != null)
                {
                    enemySprite.enabled = false;
                }

                Rigidbody2D enemyRb =
                    defeatedEnemy.GetComponent<Rigidbody2D>();

                if (enemyRb != null)
                {
                    enemyRb.linearVelocity = Vector2.zero;
                    enemyRb.simulated = false;
                }

                defeatedEnemy.enabled = false;
            }
        }
        else
        {
            string a = enemy.enemyName + "에게 " + GameData.attack;
            EnemyTurn(a + " 피해!");
        }
    }

    public void UsePotion()
    {
        if (GameData.potions > 0)
        {
            GameData.potions -= 1;
            playerStats.AddHp(potionHeal);
            EnemyTurn("물약으로 체력 회복!");
        }
        else
        {
            messageText.text = "물약이 없다.";
        }
    }

    void EnemyTurn(string message)
    {
        messageText.text = message + " 반격 -" + enemy.attack;

        if (GameData.hp <= enemy.attack)
        {
            End();
        }

        playerStats.Damage(enemy.attack);
    }

    public void Run()
    {
        End();
        enemy.Rest();
    }

    void End()
    {
        inBattle = false;
        Time.timeScale = 1f;
        panel.SetActive(false);
    }
}
