
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ItemInspect : MonoBehaviour
{
    public GameObject itemPanel;
    public Image itemImage;
    public Sprite itemSprite;

    private bool isNear = false;

    void Update()
    {
        if (itemPanel.activeSelf)
        {
            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                itemPanel.SetActive(false);
            }

            return;
        }

        if (isNear && Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            itemImage.sprite = itemSprite;
            itemPanel.SetActive(true);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isNear = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isNear = false;
        }
    }
}
