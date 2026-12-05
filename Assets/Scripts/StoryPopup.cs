
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StoryPopup : MonoBehaviour
{
    public static StoryPopup instance;

    public TMP_Text storyTitle;
    public TMP_Text messageID;
    public TMP_Text storyText;
    public TMP_Text closingText;
    public TMP_Text finalText;

    private GameObject[] hud;
    private bool[] hudStates;
    private bool isOpen;
    private bool loadEndAfterClose;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (SceneManager.GetActiveScene().name == "StartPhase")
        {
            ShowFirstStory();
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (isOpen && Input.GetKeyDown(KeyCode.E))
        {
            CloseStory();
        }
    }

    public void ShowFirstStory()
    {
        loadEndAfterClose = false;

        storyTitle.text = "A STORY OF BETRAYAL";
        messageID.text = "001";

        storyText.text =
            "Once a loyal defender of his own kind, a robot was betrayed by the very people he swore to protect. For daring to fight for justice, his heart was torn away and hidden beyond a series of deadly obstacles and mysterious puzzles.\n\n" +
            "Now, surviving on a backup energy source, he begins a journey to reclaim what was stolen from him.";

        closingText.text =
            "They may have taken his heart, but they couldn't take his will.";

        finalText.text =
            "HE WILL BOUNCE BACK. HE WILL.";

        OpenStory();
    }

    public void ShowSecondStory()
    {
        loadEndAfterClose = true;

        storyTitle.text = "THE RETURN";
        messageID.text = "002";

        storyText.text =
            "With his heart finally restored, the robot returned to his home planet—not as the broken machine they once dismantled, but as the warrior they had feared all along.\n\n" +
            "He stood against those who betrayed him, fought for the justice they tried to bury, and defeated them all.";

        closingText.text =
            "After everything he had endured, he finally looked at his enemies and said: I BOUNCED BACK.";

        finalText.text =
            "And this time, nobody could take his heart away.";

        OpenStory();
    }

    void OpenStory()
    {
        Transform parent = transform.parent;

        hud = new GameObject[parent.childCount - 1];
        hudStates = new bool[hud.Length];

        int index = 0;

        foreach (Transform item in parent)
        {
            if (item.gameObject != gameObject)
            {
                hud[index] = item.gameObject;
                hudStates[index] = item.gameObject.activeSelf;

                item.gameObject.SetActive(false);
                index++;
            }
        }

        gameObject.SetActive(true);
        isOpen = true;
    }

    void CloseStory()
    {
        isOpen = false;
        gameObject.SetActive(false);

        for (int i = 0; i < hud.Length; i++)
        {
            hud[i].SetActive(hudStates[i]);
        }

        if (loadEndAfterClose)
        {
            SceneManager.LoadScene("TheEnd");
        }
    }
}
