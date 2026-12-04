using UnityEngine;

public class SceneChangeBtn_P2O : Interactable
{
    public override void Interact()
    {
        LoadingScreen.GoToScene("Phase2Obstacle");
    }
}