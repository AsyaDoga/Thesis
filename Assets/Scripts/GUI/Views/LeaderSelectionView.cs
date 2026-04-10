using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeaderSelectionView : LeaderSelectionTutorialView
{
    public override void Initialize()
    {
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);
        UIManager.ActivateNextButton(false);
        UIManager.ActivateBackButton(false);
    }
    protected override Model[] GetLeaderSelections(int playerIndex)
    {
        return gameManager.players[playerIndex].party.ToArray();
    }
    protected override Sprite GetSprite(int playerIndex, int spriteIndex)
    {
        return gameManager.players[playerIndex].party[spriteIndex].character.sprite;
    }
    protected override void ButtonAction(int playerIndex, int leaderIndex, GameObject player, PlayerPic pic)
    {
        player.GetComponent<Carousel>().HandleSelection(pic);
        CheckForNextScreen();

        gameManager.players[playerIndex].SetLeader(leaderIndex);
    }
}
