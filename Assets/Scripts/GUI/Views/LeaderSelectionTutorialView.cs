using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeaderSelectionTutorialView : CarouselView
{
    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        for (int i = 0; i < GetPlayerCount(); i++)
        {
            GameObject player = Utility.Instance.CreateObject(playerModelsPrefab, container);
            Character[] characters = GetLeaderSelections(i);
            player.GetComponent<Carousel>().SetText("Player " + (i + 1));

            for (int j = 0; j < characters.Length; j++)
            {
                PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, player.GetComponent<Carousel>().contentArea).GetComponent<PlayerPic>();
                pic.Initialize(GetSprite(i, j));
            }
        }
    }

    protected virtual Character[] GetLeaderSelections(int playerIndex)
    {
        return new Character[] { gameManager.players[playerIndex].GetLeader() };
    }
    protected virtual Sprite GetSprite(int playerIndex, int spriteIndex)
    {
        return gameManager.players[playerIndex].GetLeader().sprite;
    }
    protected virtual void ButtonAction()
    {
    }
}
