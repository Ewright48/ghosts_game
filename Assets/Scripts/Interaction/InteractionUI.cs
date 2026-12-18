using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class InteractionUI : MonoBehaviour
{
    public static InteractionUI Instance;

    [Header("UI")]
    public GameObject panel;
    public TMP_Text messageText;
    public Button yesButton;
    public Button noButton;
    public Button closeButton;
    public TMP_Text yesButtonText;
    public TMP_Text noButtonText;

    [Header("Цвета выбора")]
    public Color selectedColor = new Color(1f, 0.85f, 0f);
    public Color normalColor = new Color(0.7f, 0.7f, 0.7f);

    private InteractableObject current;
    private bool waitingChoice;
    private int selectedIndex = 0;
    private int openedFrame;
    private int lastActionFrame = -1;

    public bool IsOpen => panel != null && panel.activeSelf;
    public bool CanPlayerInteract => !IsOpen && Time.frameCount != lastActionFrame;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);

        yesButton.interactable = false;
        noButton.interactable = false;

        closeButton.onClick.AddListener(Close);
    }

    public void ShowFor(InteractableObject obj)
    {
        current = obj;
        panel.SetActive(true);
        openedFrame = Time.frameCount;
        lastActionFrame = Time.frameCount;

        messageText.text = obj.GetDisplayText();

        bool hasAfterUse = obj.isUsed && !string.IsNullOrEmpty(obj.afterUseText);
        bool isChoice = obj.interactionType == InteractionType.YesNoChoice && !hasAfterUse;

        yesButton.gameObject.SetActive(isChoice);
        noButton.gameObject.SetActive(isChoice);
        closeButton.gameObject.SetActive(!isChoice);

        if (isChoice)
        {
            selectedIndex = 0;
            waitingChoice = true;

            yesButtonText.text = obj.yesButtonLabel;
            noButtonText.text = obj.noButtonLabel;
            UpdateChoiceHighlight();
        }
        else
        {
            waitingChoice = false;
        }
    }

    private void Update()
    {
        if (!IsOpen) return;
        if (Time.frameCount == openedFrame) return;

        var kb = Keyboard.current;
        if (kb == null) return;

        if (waitingChoice)
        {
            if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame)
            {
                selectedIndex = 0;
                UpdateChoiceHighlight();
            }
            else if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame)
            {
                selectedIndex = 1;
                UpdateChoiceHighlight();
            }

            if (kb.eKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
            {
                if (selectedIndex == 0) OnYes();
                else OnNo();
            }
        }
        else
        {
            if (kb.eKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)
            {
                Close();
            }
        }
    }

    private void UpdateChoiceHighlight()
    {
        if (current == null) return;

        bool yesSelected = selectedIndex == 0;

        yesButtonText.color = yesSelected ? selectedColor : normalColor;
        noButtonText.color = yesSelected ? normalColor : selectedColor;

        string yesLabel = string.IsNullOrEmpty(current.yesButtonLabel) ? "Да" : current.yesButtonLabel;
        string noLabel = string.IsNullOrEmpty(current.noButtonLabel) ? "Нет" : current.noButtonLabel;

        yesButtonText.text = (yesSelected ? "> " : "  ") + yesLabel;
        noButtonText.text = (!yesSelected ? "> " : "  ") + noLabel;
    }

    private void OnYes()
    {
        if (current == null) return;

        lastActionFrame = Time.frameCount;
        waitingChoice = false;
        messageText.text = current.yesText;
        current.ApplyYesResult();

        yesButton.gameObject.SetActive(false);
        noButton.gameObject.SetActive(false);
        closeButton.gameObject.SetActive(true);
    }

    private void OnNo()
    {
        if (current == null) return;

        lastActionFrame = Time.frameCount;
        waitingChoice = false;
        messageText.text = current.noText;
        current.ApplyNoResult();

        yesButton.gameObject.SetActive(false);
        noButton.gameObject.SetActive(false);
        closeButton.gameObject.SetActive(true);
    }

    public void Close()
    {
        lastActionFrame = Time.frameCount;
        panel.SetActive(false);
        current = null;
        waitingChoice = false;
    }
}