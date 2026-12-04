using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleManager : MonoBehaviour
{
    public ItemData[] correctOrder;
    public bool puzzleSolved = false;

    private int currentIndex = 0;

    public bool IsCorrect(ItemData item)
    {
        Debug.Log("Expected: " + correctOrder[currentIndex].name +
              " | Trying: " + item.name +
              " | Index: " + currentIndex);

        return item == correctOrder[currentIndex];
    }

    public void Advance()
    {
        currentIndex++;

        if (currentIndex >= correctOrder.Length)
        {
            puzzleSolved = true;

            
        }
    }
}
