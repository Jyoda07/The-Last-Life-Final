using UnityEngine;
using UnityEngine.SceneManagement;
public class PlaySceneLoader:MonoBehaviour
{
    public void LoadPlayScene()
    {
        LoadingScreen.GoToScene("StartPhase");
    }
}
