using System.Collections.Generic;
using UnityEngine;

public abstract class ViewWithPic: AView
{
    [SerializeField] protected PlayerPic currentPlayer;

    public override void DoShow(object args)
    {
        base.DoShow(args);
        UIManager.ActivateNextButton(false);

        currentPlayer.Initialize(GetCurrentPlayer().GetActiveModel().character.sprite);
    }

    protected abstract Player GetCurrentPlayer();
    protected int GetActivePlayerIndex()
    {
        return gameManager.activePlayerIndex;
    }
    protected int GetReactivePlayerIndex()
    {
        return GetActivePlayerIndex() == 0 ? 1 : 0;
    }
}