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

        if (isReaction() && gameManager.isPvP)
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPActionView>(), false, true));
        else
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPResolutionView>(), false, true));

        playerModels.HandleSelection(pic);
        CheckForNextScreen();

        gameManager.players[GetCurrentPlayerIndex()].SetRelatedCharacter(index);
        gameManager.players[GetCurrentPlayerIndex()].SetAction(Player.PlayerAction.Assist);
    }
    protected override List<Character> Modify(List<Character> list)
    {
        List<Character> result = list;
        list.RemoveAt(gameManager.players[GetCurrentPlayerIndex()].activeCharacterIndex);
        return result;
    }
}
