using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPAssistView : TacticalPhaseView
{
    public override void Initialize()
    {
    }

    // TODO exclude current chosen model as reactive

    protected override int GetCurrentPlayerIndex()
    {
        return isReaction() ? GetReactivePlayerIndex() : GetActivePlayerIndex();
    }

    protected override int GetShownPlayerIndex()
    {
        return GetCurrentPlayerIndex();
    }
    protected override void ButtonAction(PlayerPic pic, int index)
    {
        base.ButtonAction(pic, index);

        if (isReaction())
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPActionView>(), false, true));
        else
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPResolutionView>(), false, true));

        playerModels.HandleSelection(pic);
        CheckForNextScreen();
    }
}
