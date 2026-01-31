using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private string triggerID = "";
    [SerializeField] private Sprite openSprite;
    [SerializeField] private Sprite closedSprite;

    private bool isOpen = false;
    private Collider2D col;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        PressurePlate.OnPlateToggled += (id, pressed) =>
        {
            if (id == triggerID)
            {
                SwitchDoor(pressed);
            }
        };
    }

    private void SwitchDoor(bool open)
    {
        Debug.Log($"SwitchDoor: {open}");
        if (open)
        {
            OpenDoor();
        }
        else
        {
            CloseDoor();
        }
    }


    public void OpenDoor()
    {
        Debug.Log("OpenDoor");
        isOpen = true;
        sr.sprite = openSprite;
        col.enabled = false;
    }

    public void CloseDoor()
    {
        Debug.Log("CloseDoor");
        if (!isOpen) return;
        isOpen = false;
        sr.sprite = closedSprite;
        col.enabled = true;
    }

}
