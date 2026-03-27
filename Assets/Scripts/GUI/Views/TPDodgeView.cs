using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPDodgeView : TacticalPhaseView
{
    public override void Initialize()
    {
    }

    protected override int GetCurrentPlayerIndex()
    {
        return isReaction() ? GetReactivePlayerIndex() : GetActivePlayerIndex();
    }

    protected override int GetShownPlayerIndex()
    {
        return isReaction() ? GetActivePlayerIndex() : GetReactivePlayerIndex();
    }
    protected override void ButtonAction(PlayerPic pic, int index)
    {
        base.ButtonAction(pic, index);

        if (isReaction() && gameManager.isPvP)
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPActionView>(), false, true));
        else
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPResolutionView>(), false, true));

        playerModels.HandleSelection(pic);
        CheckForNextScreen();

        gameManager.players[GetCurrentPlayerIndex()].SetRelatedCharacter(index);
        gameManager.players[GetCurrentPlayerIndex()].SetAction(Player.PlayerAction.Dodge);
    }

    protected override List<Model> Modify(List<Model> list)
    {
        if (gameManager.isReacting)
        {
            List<Model> result = new List<Model>();
            result.Add(gameManager.players[gameManager.activePlayerIndex].GetActiveModel());
            return result;
        }
        else
            return list;
    }
}
