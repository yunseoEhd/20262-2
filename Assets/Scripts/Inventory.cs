
using UnityEngine;
using TMPro;

public class Inventory : MonoBehaviour
{
    public int keys = 0;
    public TMP_Text keyText;

    [Header("열쇠 획득 효과음")]
    public AudioSource keyAudioSource;

    public void AddKey()
    {
        keys += 1;
        keyText.text = "열쇠 " + keys;

        if (keyAudioSource != null)
            keyAudioSource.Play();
    }

    // 열쇠 개수 초기화
    public void ResetKeys()
    {
        keys = 0;
        keyText.text = "열쇠 " + keys;
    }
}
