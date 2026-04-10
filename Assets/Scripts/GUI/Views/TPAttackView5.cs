using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TPAttackView5 : TacticalPhaseView
{
    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPAttackView4>()));
        UIManager.ActivateNextButton(true);
    }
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

        Player player = gameManager.players[GetCurrentPlayerIndex()];

        playerModels.HandleSelection(pic);
        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPAttackView4>()));

        player.GetActiveModel().friendlyFireIndex = index;
    }

    protected override List<Model> Modify(List<Model> list)
    {
        List<Model> result = new List<Model>(list);
        result.RemoveAt(gameManager.players[GetCurrentPlayerIndex()].activeCharacterIndex);
        return result;
    }
}
