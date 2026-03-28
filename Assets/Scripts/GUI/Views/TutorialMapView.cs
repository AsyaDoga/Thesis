using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TutorialMapView : AView
{
    [SerializeField] GameObject gridPrefab;
    public override void Initialize()
    {
        GridManager gridManager = Utility.Instance.CreateObject(gridPrefab).GetComponent<GridManager>();
        Utility.Instance.DoActionAfter(0.1f, () => gridManager.Initialize());
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);
        UIManager.Instance.canvas.renderMode = RenderMode.ScreenSpaceCamera;

        if (!gameManager.isPvP)
        {
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<StrategicPhaseView>()));
            gameManager.startingPlayerIndex = 0;
            gameManager.activePlayerIndex = 0;
        }
    }

    public override void DoHide()
    {
        base.DoHide();
        UIManager.Instance.canvas.renderMode = RenderMode.ScreenSpaceOverlay;
    }
}
