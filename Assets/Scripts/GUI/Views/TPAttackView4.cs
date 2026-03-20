using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TPAttackView4 : AView
{
    [SerializeField] TextMeshProUGUI infoText;
    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateBackButton(false);

        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetPrevView() == UIManager.GetView<TPReactionView>()
            ? UIManager.GetView<TPActionView>() : UIManager.GetView<TPResolutionView>(), false, true));
        UIManager.ActivateNextButton(true);

        // TODO set strike value
        infoText.text = "Your strike value will be " + 1; 
    }
}
