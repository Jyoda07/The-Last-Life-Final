using UnityEngine;
using UnityEngine.SceneManagement;

public class Map : MonoBehaviour
{
    [SerializeField] GameObject image;

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Phase2Puzzle")
        {
            if (Input.GetKeyDown(KeyCode.M))
            {
                image.SetActive(!image.activeSelf);
            }
        }
    }
}
