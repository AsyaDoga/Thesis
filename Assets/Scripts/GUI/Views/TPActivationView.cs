using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class TPActivationView : TacticalPhaseView
{
    public override void Initialize()
    {
    }

    protected override int GetCurrentPlayerIndex()
    {
        return GetActivePlayerIndex();
    }
    protected override int GetShownPlayerIndex()
    {
        return GetCurrentPlayerIndex();
    }
    /*protected override AView GetNextView()
    {
        return UIManager.GetView<TPMovementView>();
    }*/

    protected override void ButtonAction(PlayerPic pic, int index)
    {
        base.ButtonAction(pic, index);
        gameManager.activePlayerActiveModelIndex = index;
        playerModels.HandleSelection(pic);
        CheckForNextScreen();
    }

    
}
