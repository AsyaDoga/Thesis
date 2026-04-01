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

        UIManager.ActivateNextButton(true);
        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPActionView>(), false, true));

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

        // TODO handle more than 1 character selection and save them
        playerModels.HandleSelection(pic);

        if (playerModels.HasChosenAtLeastOne())
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPReactionView2>()));

        Player player = gameManager.players[GetCurrentPlayerIndex()];
        player.SetActiveCharacter(index);
        player.GetActiveModel().ChangeActivationPoints(-1);
    }

    protected override List<Model> Modify(List<Model> list)
    {
        List<Model> result = new List<Model>();
        foreach (Model m in list)
        {
            if (m.currentActivationPoints > 0 && m.state != Model.State.INCAPACITATED)
                result.Add(m);
        }
        return result;
    }
}
