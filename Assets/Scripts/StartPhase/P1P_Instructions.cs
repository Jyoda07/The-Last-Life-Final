using UnityEngine;
using UnityEngine.SceneManagement;

public class P1P_Instructions : MonoBehaviour
{
    [SerializeField] GameObject image;

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Phase1Puzzle")
        {
            if (Input.GetKeyDown(KeyCode.I))
            {
                image.SetActive(!image.activeSelf);
            }
        }
    }
}
