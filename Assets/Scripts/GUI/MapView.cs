using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapView : AView
{
    [SerializeField] public Button reshuffleButton;
    [SerializeField] public GridManager gridManager;

    public override void Initialize()
    {      
        reshuffleButton.onClick.RemoveAllListeners();
        reshuffleButton.onClick.AddListener(ButtonClickAction);
        ButtonClickAction();
    }

    void ButtonClickAction()
    {
        gridManager.Initialize();
    }
}