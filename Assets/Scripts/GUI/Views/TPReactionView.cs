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

        playerModels.HandleSelection(pic);

        if (playerModels.HasChosenAtLeastOne())
            UIManager.OverrideNextButton(delegate
            {
                Player player = gameManager.players[GetCurrentPlayerIndex()];
                player.AddActiveCharacter(index);
                player.GetActiveModel().ChangeActivationPoints(-1);
                UIManager.Show(UIManager.GetView<TPReactionView2>());
            });        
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
