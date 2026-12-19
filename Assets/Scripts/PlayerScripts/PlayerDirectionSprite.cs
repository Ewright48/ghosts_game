using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDirectionSprite : MonoBehaviour
{
    [Header("Спрайты направлений")]
    public Sprite spriteDown;
    public Sprite spriteUp;
    public Sprite spriteLeft;
    public Sprite spriteRight;
    public SpriteRenderer spriteRenderer;

    private Vector2 lastDirection = Vector2.down;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // Не меняем спрайт при открытом окне выбора Да/Нет
        if (InteractionUI.Instance != null && InteractionUI.Instance.IsOpen)
            return;

        var kb = Keyboard.current;
        if (kb == null || spriteRenderer == null) return;

        Vector2 dir = Vector2.zero;

        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) dir.y = 1;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) dir.y = -1;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) dir.x = 1;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) dir.x = -1;

        if (dir.sqrMagnitude > 0.01f)
        {
            dir.Normalize();
            lastDirection = dir;

            if (Mathf.Abs(dir.x) >= Mathf.Abs(dir.y))
            {
                spriteRenderer.sprite = dir.x > 0 ? spriteRight : spriteLeft;
            }
            else
            {
                spriteRenderer.sprite = dir.y > 0 ? spriteUp : spriteDown;
            }
        }
    }
}