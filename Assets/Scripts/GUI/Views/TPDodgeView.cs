using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPDodgeView : TacticalPhaseView
{
    public override void Initialize()
    {
    }

    /*public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);

        bool isReaction = UIManager.GetPrevView() == UIManager.GetView<TPReactionView>();
        int reactivePlayerIndex = gameManager.activePlayerIndex == 0 ? 1 : 0;

        playerPic.Initialize(characterManager.GetPartyLeader(isReaction ? gameManager.activePlayerIndex : reactivePlayerIndex).sprite);

        Character[] playerCharacters = characterManager.GetParty(isReaction ? gameManager.activePlayerIndex : reactivePlayerIndex);

        for (int i = 0; i < playerCharacters.Length; i++)
        {
            int a = i;
            PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, continerPlayer).GetComponent<PlayerPic>();
            pic.Initialize(characterManager.GetParty(isReaction ? gameManager.activePlayerIndex : reactivePlayerIndex)[i].sprite, delegate
            {
                if (isReaction)
                    UIManager.Show(UIManager.GetView<TPActionView>(), false, true);
                else
                    UIManager.Show(UIManager.GetView<TPResolutionView>(), false, true);
            });
        }
    }*/

    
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

        if (isReaction() && gameManager.isPvP)
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPActionView>(), false, true));
        else
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPResolutionView>(), false, true));

        playerModels.HandleSelection(pic);
        CheckForNextScreen();

        gameManager.players[GetCurrentPlayerIndex()].SetRelatedCharacter(index);
        gameManager.players[GetCurrentPlayerIndex()].SetAction(Player.PlayerAction.Dodge);
    }
}
