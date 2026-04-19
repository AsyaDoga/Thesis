using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPDeathblowView : TacticalPhaseView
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
        return isReaction() ? GetActivePlayerIndex() : GetReactivePlayerIndex();
    }
    protected override void ButtonAction(PlayerPic pic, int index)
    {
        base.ButtonAction(pic, index);

        playerModels.HandleSelection(pic);
        CheckForNextScreen();

        Player player = gameManager.players[GetCurrentPlayerIndex()];
        player.SetRelatedCharacter(index);
        player.GetActiveModel().SetAction(Model.PlayerAction.Deathblow);

        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPDeathblowView2>()));
    }

    protected override List<Model> Modify(List<Model> list)
    {
        List<Model> result = new List<Model>();
        foreach (Model m in list)
            if (m.state == Model.State.INCAPACITATED)
                result.Add(m);
        playerModels.SetText(result.Count == 0 ? "No incapacitated model!" : "Choose an incapacitated model to deathblow");
        return result;
    }
}
