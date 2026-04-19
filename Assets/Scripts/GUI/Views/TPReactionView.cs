using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TPReactionView : TacticalPhaseView
{
    int chosenIndex;
    public override void Initialize()
    {
    }
    public override void DoShow(object args)
    {
        gameManager.isReacting = true;

        base.DoShow(args);

        UIManager.ActivateBackButton(false);
        UIManager.ActivateNextButton(true);

        playerModels.Reset();
        UIManager.OverrideNextButton(delegate 
        {
            if (playerModels.HasChosenAtLeastOne())
            {
                Player player = gameManager.players[GetCurrentPlayerIndex()];
                player.AddActiveCharacter(chosenIndex);
                player.GetActiveModel().ChangeActivationPoints(-1);

                UIManager.Show(player.IsActiveModelPanicked() ?
                                UIManager.GetView<PanickedView>() :
                                UIManager.GetView<TPReactionView2>());
            }
            else
            {
                UIManager.Show(gameManager.players[GetActivePlayerIndex()].IsActiveModelPanicked() ?
                                                                UIManager.GetView<TPResolutionView>() :
                                                                UIManager.GetView<TPActionView>());
            }
        });

        if (gameManager.IsCurrentPlayerEnemy())
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPResolutionView>()));
    }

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

        playerModels.HandleSelection(pic);

        chosenIndex = index;
    }

    protected override List<Model> Modify(List<Model> list)
    {
        List<Model> result = new List<Model>();
        foreach (Model m in list)
        {
            if (m.currentActivationPoints > 0 && 
                m.state != Model.State.INCAPACITATED &&
                !m.isActivated)
                result.Add(m);
        }
        return result;
    }
}
