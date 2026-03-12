using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapView : AView
{
    [SerializeField] public Button reshuffleButton;

    public override void Initialize()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        reshuffleButton.onClick.RemoveAllListeners();
        reshuffleButton.onClick.AddListener(ButtonClickAction);
        ButtonClickAction();
    }

    void ButtonClickAction()
    {
        gameManager.CreateNewMap();
    }
}