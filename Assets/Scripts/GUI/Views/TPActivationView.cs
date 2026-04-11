using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class TPActivationView : TacticalPhaseView
{
    public override void Initialize()
    {
    }
    public override void DoShow(object args)
    {
        gameManager.isReacting = false;

        base.DoShow(args);

        UIManager.OverrideNextButton(() => UIManager.Show(
            gameManager.players[GetCurrentPlayerIndex()].GetActiveModel().state == Model.State.PANICKED ?
            UIManager.GetView<PanickedView>() :
            UIManager.GetView<TPMovementView>()));
    }

    protected override int GetCurrentPlayerIndex()
    {
        return GetActivePlayerIndex();
    }
    protected override int GetShownPlayerIndex()
    {
        return GetCurrentPlayerIndex();
    }
    protected override bool ShowLeader()
    {
        return true;
    }
    protected override void ButtonAction(PlayerPic pic, int index)
    {
        base.ButtonAction(pic, index);

        Player player = gameManager.players[GetCurrentPlayerIndex()];
        player.AddActiveCharacter(index);
        player.GetActiveModel().ChangeActivationPoints(-1);

        playerModels.HandleSelection(pic);
        CheckForNextScreen();
    }
    protected override List<Model> Modify(List<Model> list)
    {
        List<Model> result = new List<Model>();
        foreach(Model m in list)
        {
            if (m.currentActivationPoints > 0 && m.state != Model.State.INCAPACITATED && m.state != Model.State.DEAD)
                result.Add(m);
        }
        return result;
    }
}
