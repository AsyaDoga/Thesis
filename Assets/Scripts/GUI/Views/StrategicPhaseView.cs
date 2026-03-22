using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StrategicPhaseView : AView
{
    [SerializeField] PlayerPic activePlayer;
    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateBackButton(false);
        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<UpkeepPhaseView>()));

        activePlayer.Initialize(gameManager.players[gameManager.activePlayerIndex].GetLeader().character.sprite);
    }
}
