using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPAssistView : TacticalPhaseView
{
    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);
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

        SetNextScreen();

        playerModels.HandleSelection(pic);
        CheckForNextScreen();

        player.SetRelatedCharacter(index);
        player.GetActiveModel().SetAction(Model.PlayerAction.Assist);
    }
    protected override List<Model> Modify(List<Model> list)
    {
        List<Model> result = new List<Model>(list);
        result.RemoveAt(gameManager.players[GetCurrentPlayerIndex()].activeCharacterIndex);
        return result;
    }
}
