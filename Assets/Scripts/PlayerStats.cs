
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public TMP_Text statText;
    public GameObject gameOverPanel;

    public int potionHeal = 5;

    [Header("게임오버 BGM")]
    public AudioSource normalBGM;
    public AudioSource battleBGM;
    public AudioSource gameOverBGM;

    private bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        Refresh();
    }

    void Update()
    {
        if (isGameOver)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.qKey.wasPressedThisFrame)
        {
            UsePotion();
        }
    }

    public void Refresh()
    {
        string a = "체력 " + GameData.hp + " / " + GameData.maxHp;
        string b = "\n공격력 " + GameData.attack;

        statText.text = a + b + "\n물약 " + GameData.potions;
    }

    public void AddHp(int amount)
    {
        GameData.hp += amount;

        if (GameData.hp > GameData.maxHp)
            GameData.hp = GameData.maxHp;

        Refresh();
    }

    public void UsePotion()
    {
        if (GameData.potions <= 0)
            return;

        if (GameData.hp >= GameData.maxHp)
            return;

        GameData.potions--;

        AddHp(potionHeal);
    }

    public void AddAttack(int amount)
    {
        GameData.attack += amount;
        Refresh();
    }

    public void AddPotion(int amount)
    {
        GameData.potions += amount;
        Refresh();
    }

    public void Damage(int amount)
    {
        if (isGameOver)
            return;

        GameData.hp -= amount;

        Refresh();

        if (GameData.hp <= 0)
        {
            isGameOver = true;

            // 기존 BGM 정지
            if (normalBGM != null)
                normalBGM.Stop();

            if (battleBGM != null)
                battleBGM.Stop();

            // 게임오버 BGM 재생
            if (gameOverBGM != null)
                gameOverBGM.Play();

            Time.timeScale = 0f;

            gameOverPanel.SetActive(true);
        }
    }

    public void Restart()
    {
        GameData.Reset();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
