
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class DialogueBox : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;

    public GameObject choicePanel;
    public TMP_Text choiceText1;
    public TMP_Text choiceText2;

    public Image portraitImage;

    public bool isOpen = false;

    public Talk nearTalk;
    public Door nearDoor;

    public Talk activationTalk;
    public Enemy[] enemiesToActivate;

    public Talk battleTalk;
    public Battle battleAfterTalk;

    private Talk current;
    private int index = 0;
    private bool choosing = false;
    private int pick = 1;

    private float defaultBodyFontSize;

    private bool battleAlreadyStarted = false;

    void Awake()
    {
        defaultBodyFontSize = bodyText.fontSize;

        if (portraitImage != null)
            portraitImage.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        Keyboard kb = Keyboard.current;

        if (kb == null)
            return;

        if (choosing)
        {
            bool up = kb.upArrowKey.wasPressedThisFrame;
            bool down = kb.downArrowKey.wasPressedThisFrame;

            if (up)
            {
                pick = 1;
                DrawChoices();
            }

            if (down)
            {
                pick = 2;
                DrawChoices();
            }

            if (kb.eKey.wasPressedThisFrame)
                Choose(pick);
        }
        else if (kb.eKey.wasPressedThisFrame)
        {
            if (isOpen)
                Next();
            else if (nearTalk != null)
                Open(nearTalk);
            else if (nearDoor != null)
                nearDoor.Use();
        }
    }

    public void Open(Talk talk)
    {
        current = talk;
        index = 0;
        isOpen = true;

        panel.SetActive(true);

        if (current.itemPanel != null)
            current.itemPanel.SetActive(true);

        ShowLine();
    }

    void ShowLine()
    {
        nameText.text = current.lines[index].speaker;
        bodyText.text = current.lines[index].text;

        bodyText.fontSize = defaultBodyFontSize;

        if (current.lines[index].fontSize > 0)
            bodyText.fontSize = current.lines[index].fontSize;

        Sprite face = current.lines[index].portrait;

        if (portraitImage != null)
        {
            portraitImage.sprite = face;
            portraitImage.gameObject.SetActive(face != null);
        }

        bool last = index == current.lines.Length - 1;

        if (last && current.choice1 != "")
            ShowChoices();
    }

    void Next()
    {
        index += 1;

        if (index < current.lines.Length)
            ShowLine();
        else
            Close();
    }

    void ShowChoices()
    {
        choosing = true;
        pick = 1;

        DrawChoices();

        choicePanel.SetActive(true);
    }

    void DrawChoices()
    {
        choiceText1.text = "   " + current.choice1;
        choiceText2.text = "   " + current.choice2;

        if (pick == 1)
            choiceText1.text = "> " + current.choice1;
        else
            choiceText2.text = "> " + current.choice2;
    }

    void Choose(int number)
    {
        Talk chosen = current;

        Close(false);

        if (chosen == null)
            return;

        if (number == 1)
            chosen.onChoice1.Invoke();
        else
            chosen.onChoice2.Invoke();

        chosen.OnDialogueFinished();

        CheckEnemyActivation(chosen);
        StartBattleIfTarget(chosen);
    }

    void CheckEnemyActivation(Talk finishedTalk)
    {
        if (finishedTalk == activationTalk)
        {
            if (enemiesToActivate != null)
            {
                foreach (Enemy enemy in enemiesToActivate)
                {
                    if (enemy != null)
                        enemy.ActivateChase();
                }
            }
        }
    }

    void StartBattleIfTarget(Talk finishedTalk)
    {
        if (finishedTalk != battleTalk || battleAfterTalk == null)
            return;

        // 첫 번째 대화가 끝나면 첫 번째 전투 시작
        if (!battleAlreadyStarted)
        {
            battleAlreadyStarted = true;
            battleAfterTalk.StartBattleImmediately();
        }
        // 첫 번째 승리 후 대사가 끝나면 부활 및 두 번째 전투
        else if (battleAfterTalk.waitingForSecondBattle)
        {
            battleAfterTalk.ReviveForSecondBattle();
        }
    }

    void Close(bool notifyTalk = true)
    {
        Talk finishedTalk = current;

        choosing = false;
        isOpen = false;

        panel.SetActive(false);
        choicePanel.SetActive(false);

        if (current != null && current.itemPanel != null)
            current.itemPanel.SetActive(false);

        if (portraitImage != null)
            portraitImage.gameObject.SetActive(false);

        current = null;

        if (notifyTalk && finishedTalk != null)
        {
            finishedTalk.OnDialogueFinished();

            CheckEnemyActivation(finishedTalk);
            StartBattleIfTarget(finishedTalk);
        }
    }
}
