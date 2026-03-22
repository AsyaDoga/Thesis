using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class TPActivationView : TacticalPhaseView
{
    public override void Initialize()
    {
    }
    public override void DoShow(object args)
    {
        gameManager.isReacting = false;

        base.DoShow(args);

        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPMovementView>()));
    }

    protected override int GetCurrentPlayerIndex()
    {
        return GetActivePlayerIndex();
    }
    protected override int GetShownPlayerIndex()
    {
        return GetCurrentPlayerIndex();
    }

    protected override void ButtonAction(PlayerPic pic, int index)
    {
        base.ButtonAction(pic, index);

        gameManager.players[GetCurrentPlayerIndex()].SetActiveCharacter(index);

        playerModels.HandleSelection(pic);
        CheckForNextScreen();
    }
}
