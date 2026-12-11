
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
        if (target == null || target.battleCleared)
            return;

        enemy = target;
        enemyHp = enemy.hp;

        if (enemy.secondFormActive &&
            enemy.secondFormBattlePicture != null)
        {
            enemyImage.sprite = enemy.secondFormBattlePicture;
        }
        else
        {
            enemyImage.sprite = enemy.picture;
        }

        cursor = 0;
        startFrame = Time.frameCount;

        inBattle = true;
        Time.timeScale = 0f;

        panel.SetActive(true);
        messageText.text = enemy.startText;

        Draw();
    }

    void LateUpdate()
    {
        if (inBattle && Time.frameCount > startFrame)
        {
            Keyboard kb = Keyboard.current;

            if (kb == null)
                return;

            bool up = kb.upArrowKey.wasPressedThisFrame;
            bool down = kb.downArrowKey.wasPressedThisFrame;

            if (up && cursor > 0)
                cursor -= 1;

            if (down && cursor < actions.Length - 1)
                cursor += 1;

            Draw();

            if (kb.eKey.wasPressedThisFrame)
                actions[cursor].onSelect.Invoke();
        }
    }

    void Draw()
    {
        enemyText.text = enemy.enemyName + "  체력 " + enemyHp;

        for (int i = 0; i < menuTexts.Length; i++)
        {
            string mark = i == cursor ? "> " : "   ";

            if (i < actions.Length)
                menuTexts[i].text = mark + actions[i].text;
            else
                menuTexts[i].text = "";
        }
    }

    public void Attack()
    {
        enemyHp -= GameData.attack;

        if (enemyHp <= 0)
        {
            Battle defeatedEnemy = enemy;

            End();

            // 기존 승리 이벤트
            defeatedEnemy.onWin.Invoke();

            // 2차 모습이 활성화되기 전의 첫 승리에서만 실행
            if (!defeatedEnemy.secondFormActive)
            {
                defeatedEnemy.onFirstWin.Invoke();
            }

            // 여학생 C 전용 처리
            if (defeatedEnemy.enemyName == "여학생 C")
            {
                Enemy enemyMovement =
                    defeatedEnemy.GetComponent<Enemy>();

                if (enemyMovement != null)
                    enemyMovement.enabled = false;

                Talk studentTalk =
                    defeatedEnemy.GetComponent<Talk>();

                if (!defeatedEnemy.secondFormActive)
                {
                    if (studentTalk != null)
                        studentTalk.ChangeToAfterExitLines();

                    defeatedEnemy.waitingForSecondBattle = true;
                    defeatedEnemy.battleCleared = false;
                }
                else
                {
                    if (studentTalk != null)
                    {
                        studentTalk.ChangeToAfterSecondWinLines();
                        studentTalk.hideAfterSecondWinDialogue = true;
                    }

                    defeatedEnemy.battleCleared = true;
                }
            }
            // 선생님 전용 처리
            else if (defeatedEnemy.enemyName == "선생님")
            {
                Talk teacherTalk =
                    defeatedEnemy.GetComponent<Talk>();

                if (teacherTalk != null)
                    teacherTalk.ChangeToAfterExitLines();

                defeatedEnemy.battleCleared = true;
                defeatedEnemy.enabled = false;
            }
            else
            {
                Enemy enemyMovement =
                    defeatedEnemy.GetComponent<Enemy>();

                if (enemyMovement != null)
                    enemyMovement.enabled = false;

                Collider2D enemyCollider =
                    defeatedEnemy.GetComponent<Collider2D>();

                if (enemyCollider != null)
                    enemyCollider.enabled = false;

                SpriteRenderer enemySprite =
                    defeatedEnemy.GetComponent<SpriteRenderer>();

                if (enemySprite != null)
                    enemySprite.enabled = false;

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
            End();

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
