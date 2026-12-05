
using UnityEngine;

public class SamuraiManager : MonoBehaviour
{
    public int solveCount = 0;
    public bool isSolved = false;

    public void SamuraiSolved()
    {
        solveCount++;

        if (solveCount == 4)
        {
            isSolved = true;

            if (StoryPopup.instance != null)
            {
                StoryPopup.instance.ShowSecondStory();
            }
        }
    }
}
