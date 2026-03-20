using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TPReactionView : TacticalPhaseView
{
    public override void Initialize()
    {
    }
    public override void DoShow(object args)
    {
        gameManager.isReacting = true;

        base.DoShow(args);
    }

    // TODO HANDLE NEXT button

    protected override int GetCurrentPlayerIndex()
    {
        return GetReactivePlayerIndex();
    }
    protected override int GetShownPlayerIndex()
    {
        return GetCurrentPlayerIndex();
    }
    protected override void ButtonAction(PlayerPic pic, int index)
    {
        base.ButtonAction(pic, index);

        // TODO handle more than 1 character selection and save them
        playerModels.HandleSelection(pic);
        CheckForNextScreen();
    }
    protected override bool isReaction()
    {
        return true;
    }
}
