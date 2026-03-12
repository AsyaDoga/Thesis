using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuView : AView
{
    public Button generateMapButton;
    public Button tutorialButton;
    public Button guidanceButton;

    public override void Initialize()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        generateMapButton.onClick.RemoveAllListeners();
        tutorialButton.onClick.RemoveAllListeners();
        guidanceButton.onClick.RemoveAllListeners();

        generateMapButton.onClick.AddListener(() => SceneManager.LoadScene(gameManager.MapSceneNo()));
        tutorialButton.onClick.AddListener(() => SceneManager.LoadScene(gameManager.TutorialSceneNo()));
        guidanceButton.onClick.AddListener(() => SceneManager.LoadScene(gameManager.GuidanceSceneNo()));

        generateMapButton.onClick.AddListener(() => Utility.Instance.DoActionAfter(Time.deltaTime, gameManager.CreateNewMap));
        //tutorialButton.onClick.AddListener(() => Utility.Instance.DoActionAfter(Time.deltaTime, gameManager.CreateTutorial));
        //guidanceButton.onClick.AddListener(() => gameManager.LoadNextPhase());
    }
}