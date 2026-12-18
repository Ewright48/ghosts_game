using System;
using UnityEngine;

public enum InteractionType
{
    SimpleInspect,
    YesNoChoice
}

[Serializable]
public class ItemStateChange
{
    public string stateId;
    public Sprite newSprite;
    public bool disableAfterUse;
}

public class InteractableObject : MonoBehaviour
{
    [Header("Идентификация")]
    public string itemId;
    public string displayName;

    [Header("Тип взаимодействия")]
    public InteractionType interactionType = InteractionType.SimpleInspect;

    [Header("Текст")]
    [TextArea] public string inspectText;
    [TextArea] public string yesText;
    [TextArea] public string noText;
    public string yesButtonLabel = "Да";
    public string noButtonLabel = "Нет";

    [Header("После использования")]
    [TextArea] public string afterUseText; 

    [Header("Последствия (Да)")]
    public ItemStateChange onYesStateChange;
    public string worldEventOnYes;

    [Header("Состояние")]
    public bool isUsed = false;
    public string currentStateId = "default";

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public bool CanInteract()
    {
        return true;
    }

    public string GetDisplayText()
    {
        if (isUsed && !string.IsNullOrEmpty(afterUseText))
            return afterUseText;

        return inspectText;
    }

    public void ApplyYesResult()
    {
        bool hasAfterUse = !string.IsNullOrEmpty(afterUseText);
        bool disable = onYesStateChange != null && onYesStateChange.disableAfterUse;

     
        if (isUsed && hasAfterUse) return;

        if (hasAfterUse || disable)
            isUsed = true;

        if (onYesStateChange != null)
        {
            currentStateId = onYesStateChange.stateId;

            if (onYesStateChange.newSprite != null && spriteRenderer != null)
                spriteRenderer.sprite = onYesStateChange.newSprite;

            if (onYesStateChange.disableAfterUse)
                gameObject.SetActive(false);
        }

        if (!string.IsNullOrEmpty(worldEventOnYes))
        {
            WorldEventBus.RaiseEvent(worldEventOnYes, itemId, gameObject.scene.name);
        }
    }

    public void ApplyNoResult()
    {
      
    }
}