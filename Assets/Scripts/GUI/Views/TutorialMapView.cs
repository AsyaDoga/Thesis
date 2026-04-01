using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TutorialMapView : MapView
{
    public override void Initialize()
    {
        base.Initialize();
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(true);

        if (!gameManager.isPvP)
        {
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<StrategicPhaseView>()));
            gameManager.startingPlayerIndex = 0;
            gameManager.activePlayerIndex = 0;
        }
    }
}
