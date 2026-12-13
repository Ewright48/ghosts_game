using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDirectionalSprite : MonoBehaviour
{
    [Header("Спрайты направлений")]
    [SerializeField] private Sprite spriteDown;
    [SerializeField] private Sprite spriteUp;
    [SerializeField] private Sprite spriteLeft;
    [SerializeField] private Sprite spriteRight;

    [SerializeField] private SpriteRenderer spriteRenderer;

    private Vector2 lastDirection = Vector2.down;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                input.y = 1;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                input.y = -1;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                input.x = 1;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                input.x = -1;
        }

        if (input.sqrMagnitude > 0.01f)
        {
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
                lastDirection = input.x > 0 ? Vector2.right : Vector2.left;
            else
                lastDirection = input.y > 0 ? Vector2.up : Vector2.down;
        }

        UpdateSprite();
    }

    private void UpdateSprite()
    {
        if (lastDirection == Vector2.down)
            spriteRenderer.sprite = spriteDown;
        else if (lastDirection == Vector2.up)
            spriteRenderer.sprite = spriteUp;
        else if (lastDirection == Vector2.left)
            spriteRenderer.sprite = spriteLeft;
        else if (lastDirection == Vector2.right)
            spriteRenderer.sprite = spriteRight;
    }
}