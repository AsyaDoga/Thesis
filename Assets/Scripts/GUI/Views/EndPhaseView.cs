using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndPhaseView : AView
{
    public override void Initialize()
    {
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateBackButton(false);

        gameManager.activePlayerIndex = gameManager.activePlayerIndex == 0 ? 1 : 0;

        UIManager.CleanUpTill(UIManager.GetView<StrategicPhaseView>());
    }
}
