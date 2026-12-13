
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class Cutscene : MonoBehaviour
{
    public DialogueLine[] lines;
    public Image picture;
    public TMP_Text nameText;
    public TMP_Text bodyText;
    public string nextScene;

    private int index = 0;
    private AudioSource dialogueAudioSource;

    void Awake()
    {
        // 같은 오브젝트에 있는 Audio Source 가져오기
        dialogueAudioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        Time.timeScale = 1f;
        Show();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            // 대사 진행 효과음 재생
            if (dialogueAudioSource != null)
                dialogueAudioSource.Play();

            index += 1;

            if (index < lines.Length)
            {
                Show();
            }
            else
            {
                SceneManager.LoadScene(nextScene);
            }
        }
    }

    void Show()
    {
        nameText.text = lines[index].speaker;
        bodyText.text = lines[index].text;

        if (lines[index].portrait != null)
        {
            picture.sprite = lines[index].portrait;
        }
    }
}
