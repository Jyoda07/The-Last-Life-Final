using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    public static string nextScene;

    void Start()
    {
        StartCoroutine(Load());
    }

    IEnumerator Load()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(nextScene);
    }

    public static void GoToScene(string scene)
    {
        nextScene = scene;
        SceneManager.LoadScene("LoadingScreen");
    }
}