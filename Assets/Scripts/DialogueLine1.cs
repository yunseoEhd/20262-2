
using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    public string speaker;

    [TextArea]
    public string text;

    public Sprite portrait;

    public float fontSize = 0;

    [Header("스토리 일러스트")]
    public Sprite illustration;

    [Header("대사 전용 효과음")]
    public AudioClip soundEffect;
}
