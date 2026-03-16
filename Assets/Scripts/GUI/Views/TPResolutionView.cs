using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPResolutionView : AView
{
    public override void Initialize()
    {
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateBackButton(false);

        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<EndPhaseView>()));
    }
}
