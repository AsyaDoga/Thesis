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

    protected void CheckForNextScreen()
    {
        if (gameManager.isReacting && gameManager.isPvP)
            UIManager.Show(GetCurrentPlayer().CanStillReact() ? UIManager.GetView<TPReactionView>() :
                          (gameManager.players[GetActivePlayerIndex()].IsActiveModelPanicked() ?
                                                                UIManager.GetView<TPResolutionView>() :
                                                                UIManager.GetView<TPActionView>()));
        else
            UIManager.Show(UIManager.GetView<TPResolutionView>());
    }
}