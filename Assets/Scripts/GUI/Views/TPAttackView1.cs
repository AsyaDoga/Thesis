using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TPAttackView1 : TacticalPhaseView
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

        playerModels.HandleSelection(pic);
        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPAttackView2>(), false, true));
        CheckForNextScreen();

        gameManager.players[GetCurrentPlayerIndex()].SetRelatedCharacter(index);
        gameManager.players[GetCurrentPlayerIndex()].GetActiveModel().SetAction(Model.PlayerAction.Attack);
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
