
using UnityEngine;
using TMPro;

public class InteractionPromptUI : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private Inventory inventory;

    [Header("HUD")]
    [SerializeField] private CanvasGroup promptGroup;
    [SerializeField] private RectTransform promptRect;
    [SerializeField] private TextMeshProUGUI actionText;

    [Header("Animation")]
    [SerializeField] private float fadeSpeed = 8f;
    [SerializeField] private float scaleSpeed = 10f;
    [SerializeField] private float hiddenScale = 0.92f;

    private bool shouldShow;

    private void Awake()
    {
        promptGroup.alpha = 0f;
        promptGroup.interactable = false;
        promptGroup.blocksRaycasts = false;

        promptRect.localScale = Vector3.one * hiddenScale;
    }

    private void Update()
    {
        DetectTarget();
        AnimatePrompt();
    }

    private void DetectTarget()
    {
        shouldShow = false;

        Ray ray = new Ray(transform.position, transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, interactDistance))
            return;

        Interactable interactable =
            hit.collider.GetComponentInParent<Interactable>();

        if (interactable == null)
            return;

        // PICKUP PROMPT
        Pickable pickable = interactable as Pickable;

        if (pickable != null)
        {
            if (inventory != null &&
                inventory.IsEmpty() &&
                pickable.itemData != null)
            {
                ShowPrompt("TO PICK UP " + pickable.itemData.itemName);
            }

            return;
        }

        // BUTTON PROMPT
        Phase1PuzzleBtn puzzleButton =
            interactable as Phase1PuzzleBtn;

        if (puzzleButton != null)
        {
            ShowPrompt("TO PRESS BUTTON");
            return;
        }

        // PLACEMENT PROMPT
        PuzzlePlaceholder placeholder =
            interactable as PuzzlePlaceholder;

        if (placeholder != null)
        {
            if (inventory != null &&
                !inventory.IsEmpty() &&
                placeholder.puzzleManager != null &&
                !placeholder.puzzleManager.puzzleSolved &&
                inventory.currentItem == placeholder.requiredItem &&
                placeholder.puzzleManager.IsCorrect(inventory.currentItem))
            {
                ShowPrompt("TO PLACE " + inventory.currentItem.itemName);
            }

            return;
        }

        // OTHER INTERACTABLE OBJECTS
        ShowPrompt("TO INTERACT");
    }

    private void ShowPrompt(string message)
    {
        actionText.text = message;
        shouldShow = true;
    }

    private void AnimatePrompt()
    {
        float targetAlpha = shouldShow ? 1f : 0f;
        float targetScale = shouldShow ? 1f : hiddenScale;

        promptGroup.alpha = Mathf.MoveTowards(
            promptGroup.alpha,
            targetAlpha,
            fadeSpeed * Time.deltaTime
        );

        float blend = 1f - Mathf.Exp(-scaleSpeed * Time.deltaTime);

        promptRect.localScale = Vector3.Lerp(
            promptRect.localScale,
            Vector3.one * targetScale,
            blend
        );
    }
}

