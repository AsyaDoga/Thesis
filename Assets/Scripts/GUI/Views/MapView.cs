using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapView : AView
{
    [SerializeField] public Button reshuffleButton;

    public override void Initialize()
    {
        reshuffleButton.onClick.RemoveAllListeners();
        reshuffleButton.onClick.AddListener(ButtonClickAction);
        ButtonClickAction();
    }

    void ButtonClickAction()
    {
        gameManager.CreateNewMap();
    }
}