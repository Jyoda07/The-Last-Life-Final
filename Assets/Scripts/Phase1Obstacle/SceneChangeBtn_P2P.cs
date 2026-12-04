using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneChangeBtn_P2P : Interactable 
{
    public override void Interact() 
    {
        LoadingScreen.GoToScene("Phase2Puzzle");
    }
}
