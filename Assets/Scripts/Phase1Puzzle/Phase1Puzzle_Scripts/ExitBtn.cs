using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitBtn : Interactable
{
    public PuzzleManager manager;
    public override void Interact()
    {
        if (manager.puzzleSolved)
        {
            LoadingScreen.GoToScene("Phase1Obstacle");
        }
    }
}
