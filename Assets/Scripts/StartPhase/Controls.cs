using UnityEngine;
using UnityEngine.SceneManagement;

public class Controls : MonoBehaviour
{
    [SerializeField] GameObject image;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            image.SetActive(!image.activeSelf);
        }
    }
}
