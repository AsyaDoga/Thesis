using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapView : AView
{
    [SerializeField] public Button reshuffleButton;
    [SerializeField] GameObject gridPrefab;

    GridManager gridManager;
    public override void Initialize()
    {
        CreateNewMap();

        reshuffleButton.onClick.RemoveAllListeners();
        reshuffleButton.onClick.AddListener(CreateNewMap);       
    }

    void CreateNewMap()
    {
        if (gridManager == null) 
            gridManager = Utility.Instance.CreateObject(gridPrefab).GetComponent<GridManager>();
        Utility.Instance.DoActionAfter(0.1f, () => gridManager.Initialize());
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);
        UIManager.Instance.canvas.renderMode = RenderMode.ScreenSpaceCamera;
        UIManager.ActivateNextButton(false);
    }

    public override void DoHide()
    {
        base.DoHide();
        UIManager.Instance.canvas.renderMode = RenderMode.ScreenSpaceOverlay;
    }
}