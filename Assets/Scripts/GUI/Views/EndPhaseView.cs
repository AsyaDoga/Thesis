using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndPhaseView : AView
{
    public override void Initialize()
    {
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateBackButton(false);

        foreach (Player p in gameManager.players)
            p.ResetRound();

        gameManager.activePlayerIndex = gameManager.activePlayerIndex == 0 ? 1 : 0;

        UIManager.CleanUp();

        if (!gameManager.isPvP && gameManager.IsCurrentPlayerEnemy())
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<UpkeepPhaseView>()));
        else
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<StrategicPhaseView>()));
    }
}
