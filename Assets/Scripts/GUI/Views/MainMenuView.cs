using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuView : AView
{
    public Button generateMapButton;
    public Button tutorialButton;
    public Button assistantButton;

    public override void Initialize()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        generateMapButton.onClick.RemoveAllListeners();
        tutorialButton.onClick.RemoveAllListeners();
        assistantButton.onClick.RemoveAllListeners();

        SceneManager.sceneLoaded += (scene, mode) => gameManager.LoadNextPhase();

        generateMapButton.onClick.AddListener(() => SceneManager.LoadScene(gameManager.MapSceneNo()));
        tutorialButton.onClick.AddListener(() => SceneManager.LoadScene(gameManager.TutorialSceneNo()));
        assistantButton.onClick.AddListener(() => SceneManager.LoadScene(gameManager.GuidanceSceneNo()));

        // TODO fix here
        generateMapButton.onClick.AddListener(() => Utility.Instance.DoActionAfter(Time.deltaTime, gameManager.CreateNewMap));
    }
}