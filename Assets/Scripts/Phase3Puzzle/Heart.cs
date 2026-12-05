
using UnityEngine;

public class Heart : Interactable
{
    public SamuraiManager samuraiManager;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float moveDistance = 5f;

    private Vector3 targetPosition;
    private bool hasMoved = false;
    private bool pickedUp = false;

    private void Start()
    {
        targetPosition = transform.position + Vector3.up * moveDistance;
    }

    private void Update()
    {
        if (samuraiManager.isSolved && !hasMoved)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                hasMoved = true;
            }
        }
    }

    public override void Interact()
    {
        if (!hasMoved || pickedUp)
            return;

        pickedUp = true;

        if (StoryPopup.instance != null)
        {
            StoryPopup.instance.ShowSecondStory();
        }
    }
}
