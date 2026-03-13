using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TacticalPhaseView : AView
{
    [SerializeField] PlayerPic activePlayer;

    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        activePlayer.Initialize(characterManager.GetPartyLeader(gameManager.activePlayerIndex).sprite);
    }
}
