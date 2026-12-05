
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ObjectiveDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text objectiveText;

    void OnEnable()
    {
        SceneManager.activeSceneChanged += HandleSceneChange;
        SamuraiManager.OnSamuraiComplete += UpdateHeartObjective;

        SetObjectiveText(SceneManager.GetActiveScene().name);
    }

    void OnDisable()
    {
        SceneManager.activeSceneChanged -= HandleSceneChange;
        SamuraiManager.OnSamuraiComplete -= UpdateHeartObjective;
    }

    void HandleSceneChange(Scene oldScene, Scene newScene)
    {
        SetObjectiveText(newScene.name);
    }

    void SetObjectiveText(string sceneName)
    {
        switch (sceneName)
        {
            case "StartPhase":
                objectiveText.text = "Find the podium";
                break;

            case "Phase1Puzzle":
                objectiveText.text = "Solve the puzzle";
                break;

            case "Phase1Obstacle":
                objectiveText.text = "Complete Parkour";
                break;

            case "Phase2Puzzle":
                objectiveText.text = "Escape Maze";
                break;

            case "Phase2Obstacle":
                objectiveText.text = "Shoot All Targets";
                break;

            case "Phase3Puzzle":
                objectiveText.text = "Adjust Samurai Positions";
                break;

            default:
                objectiveText.text = "";
                break;
        }
    }

    void UpdateHeartObjective()
    {
        objectiveText.text = "Pick up your heart";
    }
}
