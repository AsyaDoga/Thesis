using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuView : AView
{
    public Button generateMapButton;
    public Button tutorialButton;
    public Button guidanceButton;

    private GameManager gameManager;
    public override void Initialize()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        generateMapButton.onClick.RemoveAllListeners();
        tutorialButton.onClick.RemoveAllListeners();
        guidanceButton.onClick.RemoveAllListeners();

        generateMapButton.onClick.AddListener(() => SceneManager.LoadScene(gameManager.MAP_SCENE_NO));
        tutorialButton.onClick.AddListener(() => SceneManager.LoadScene(gameManager.TUTORIAL_SCENE_NO));
        guidanceButton.onClick.AddListener(() => SceneManager.LoadScene(gameManager.GUIDANCE_SCENE_NO));
    }
}