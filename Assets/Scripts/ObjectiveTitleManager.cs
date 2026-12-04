using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ObjectiveTitleManager : MonoBehaviour
{
    [SerializeField] private TMP_Text objectiveTitle;

    void OnEnable()
    {
        SceneManager.activeSceneChanged += OnSceneChanged;
        UpdateObjective(SceneManager.GetActiveScene().name);
    }

    void OnDisable()
    {
        SceneManager.activeSceneChanged -= OnSceneChanged;
    }

    void OnSceneChanged(Scene oldScene, Scene newScene)
    {
        UpdateObjective(newScene.name);
    }

    void UpdateObjective(string scene)
    {
        switch (scene)
        {
            case "StartPhase":
                objectiveTitle.text = "Find the podium";
                break;

            case "Phase1Puzzle":
                objectiveTitle.text = "Solve the puzzle";
                break;

            case "Phase1Obstacle":
                objectiveTitle.text = "Complete Parkour";
                break;

            case "Phase2Puzzle":
                objectiveTitle.text = "Escape Maze";
                break;

            case "Phase2Obstacle":
                objectiveTitle.text = "Shoot All Targets";
                break;

            case "Phase3Puzzle":
                objectiveTitle.text = "Adjust Samurai Positions";
                break;

            default:
                objectiveTitle.text = "";
                break;
        }
    }
}
