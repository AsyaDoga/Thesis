using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TacticalPhaseView : CarouselView
{
    [SerializeField] protected PlayerPic currentPlayer;
    [SerializeField] protected Carousel playerModels;

    public override void DoShow(object args)
    {
        base.DoShow(args);
        UIManager.ActivateNextButton(false);

        Player p = gameManager.players[GetCurrentPlayerIndex()];
        currentPlayer.Initialize(ShowLeader() ?
                        p.GetLeader().character.sprite : p.GetActiveModel().character.sprite);

        List<Model> playerCharacters = Modify(gameManager.players[GetShownPlayerIndex()].party);

        for (int i = 0; i < playerCharacters.Count; i++)
        {
            int a = i;
            PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, container).GetComponent<PlayerPic>();
            pic.Initialize(playerCharacters[a].character.sprite, delegate
            {
                ButtonAction(pic, playerCharacters[a].index);
            }, playerCharacters[a].index); 
        }
    }

    protected virtual void SetNextScreen()
    {
        Player player = gameManager.players[GetCurrentPlayerIndex()];

        if (isReaction() && gameManager.isPvP)
            UIManager.OverrideNextButton(() => 
            UIManager.Show(player.CanStillReact() ? UIManager.GetView<TPReactionView>() :
                          (gameManager.players[GetActivePlayerIndex()].IsActiveModelPanicked() ?
                                                                UIManager.GetView<TPResolutionView>() :
                                                                UIManager.GetView<TPActionView>())));
        else
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPResolutionView>(), false, true));
    }
    protected override void CheckForNextScreen()
    {
        UIManager.ActivateNextButton(playerModels.HasChosenAtLeastOne());
    }
    protected virtual void ButtonAction(PlayerPic pic, int index)
    {
    }
    protected virtual bool isReaction()
    {
        return gameManager.isReacting;
    }
    protected abstract int GetCurrentPlayerIndex();
    protected abstract int GetShownPlayerIndex();

    protected int GetActivePlayerIndex()
    {
        return gameManager.activePlayerIndex;
    }
    protected int GetReactivePlayerIndex()
    {
        return GetActivePlayerIndex() == 0 ? 1 : 0;
    }
    protected virtual List<Model> Modify(List<Model> list)
    {
        return list;
    }
    protected virtual bool ShowLeader()
    {
        Player p = gameManager.players[GetCurrentPlayerIndex()];
        return p.activeCharacterIndex < 0;

    }
}