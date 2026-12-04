using UnityEngine;
using UnityEngine.SceneManagement;

public class Phase1PuzzleBtn : Interactable
{
    public static int count = 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCount()
    {
        count = 0;
    }

    public override void Interact()
    {
        if (count == 0)
        {
            count = 1;
            LoadingScreen.GoToScene("Phase1Puzzle");
        }
        else if (count == 1)
        {
            LoadingScreen.GoToScene("Phase2Obstacle");
        }
    }
}