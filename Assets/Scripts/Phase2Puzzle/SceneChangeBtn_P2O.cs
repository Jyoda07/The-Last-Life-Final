using UnityEngine;

public class SceneChangeBtn_P2O : Interactable
{
    public override void Interact()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Phase2Obstacle");
    }
}
