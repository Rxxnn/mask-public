using UnityEngine;
using System;
using UnityEngine.Events;

public class PressurePlate : MonoBehaviour
{
    private enum AnimationMode
    {
        Color,
        Sprite,
    }

    [SerializeField] private string triggerID = "";
    [SerializeField] private LayerMask layerMask = default;

    public static event Action<string, bool> OnPlateToggled;

    [SerializeField] private AnimationMode animationMode = default;

    public Color normalColor = Color.white;
    public Color pressedColor = Color.green;

    public Sprite normalSprite;
    public Sprite pressedSprite;

    private SpriteRenderer sr;
    private Collider2D col;
    private bool isPressed = false;
    private int player = 0;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        if (col != null)
        {
            col.isTrigger = true;
            col.includeLayers = layerMask;
            col.callbackLayers = layerMask;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        player++;
        CheckAndPress();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        player--;
        CheckAndPress();
    }
    private void CheckAndPress()
    {
        if (player > 0 && !isPressed)
        {
            isPressed = true;
            OnPlateToggled?.Invoke(triggerID, true);
        }
        else if (player <= 0 && isPressed)
        {
            isPressed = false;
            OnPlateToggled?.Invoke(triggerID, false);
        }

        if (animationMode == AnimationMode.Color)
        {
            sr.color = isPressed ? pressedColor : normalColor;
        }
        else if (animationMode == AnimationMode.Sprite)
        {
            sr.sprite = isPressed ? pressedSprite : normalSprite;
        }
    }
}