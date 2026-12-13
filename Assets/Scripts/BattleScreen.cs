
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
    public Inventory inventory;

    [Header("전투 메뉴 이동 효과음")]
    public AudioSource cursorAudioSource;

    [Header("공격 타격 효과음")]
    public AudioSource attackAudioSource;

    [Header("물약 마시는 효과음")]
    public AudioSource potionAudioSource;

    [Header("전투 BGM 설정")]
    public AudioSource normalBGM;
    public AudioSource battleBGM;

    public int potionHeal = 5;
    public bool inBattle = false;

    private Battle enemy;
    private int enemyHp;
    private int cursor = 0;
    private int startFrame = 0;

    public void StartBattle(Battle target)
    {
        if (target == null || target.battleCleared)
            return;

        enemy = target;
        enemyHp = enemy.hp;

        // 전투 시작 시 현재 형태에 맞는 이미지 적용
        UpdateEnemyImage();

        cursor = 0;
        startFrame = Time.frameCount;

        // 전투 BGM으로 변경
        if (normalBGM != null)
            normalBGM.Stop();

        if (battleBGM != null)
        {
            battleBGM.Stop();
            battleBGM.Play();
        }

        inBattle = true;
        Time.timeScale = 0f;

        panel.SetActive(true);
        messageText.text = enemy.startText;

        Draw();
    }

    // 전투 캐릭터 이미지 갱신
    void UpdateEnemyImage()
    {
        if (enemy == null || enemyImage == null)
            return;

        if (enemy.secondFormActive &&
            enemy.secondFormBattlePicture != null)
        {
            enemyImage.sprite = enemy.secondFormBattlePicture;

            Debug.Log("2차 전투 이미지 적용: " +
                      enemy.secondFormBattlePicture.name);
        }
        else
        {
            enemyImage.sprite = enemy.picture;

            Debug.Log("1차 전투 이미지 적용: " +
                      (enemy.picture != null ? enemy.picture.name : "이미지 없음"));
        }

        enemyImage.enabled = enemyImage.sprite != null;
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

            int previousCursor = cursor;

            if (up && cursor > 0)
                cursor--;

            if (down && cursor < actions.Length - 1)
                cursor++;

            if (cursor != previousCursor)
            {
                if (cursorAudioSource != null)
                    cursorAudioSource.Play();

                Draw();
            }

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
        if (attackAudioSource != null)
            attackAudioSource.Play();

        enemyHp -= GameData.attack;

        if (enemyHp <= 0)
        {
            Battle defeatedEnemy = enemy;

            End();

            defeatedEnemy.onWin.Invoke();

            if (!defeatedEnemy.secondFormActive)
                defeatedEnemy.onFirstWin.Invoke();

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
                    if (!defeatedEnemy.secondBattleKeyGranted)
                    {
                        if (inventory == null)
                            inventory = FindFirstObjectByType<Inventory>();

                        if (inventory != null)
                        {
                            inventory.AddKey();
                            defeatedEnemy.secondBattleKeyGranted = true;
                        }
                        else
                        {
                            Debug.LogError("Inventory를 찾을 수 없습니다!");
                        }
                    }

                    if (studentTalk != null)
                    {
                        studentTalk.ChangeToAfterSecondWinLines();
                        studentTalk.hideAfterSecondWinDialogue = true;
                    }

                    defeatedEnemy.battleCleared = true;
                }
            }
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
            if (potionAudioSource != null)
                potionAudioSource.Play();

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

        // 전투 BGM 종료 후 일반 BGM 재생
        if (battleBGM != null)
            battleBGM.Stop();

        if (normalBGM != null && !normalBGM.isPlaying)
            normalBGM.Play();
    }
}
