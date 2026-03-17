using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartySelectionView : CarouselView
{
    public override void Initialize()
    {
        for (int i = 0; i < GetPlayerCount(); i++)
        {
            GameObject player = Utility.Instance.CreateObject(playerModelsPrefab, container);
            Character[] playerCharacters = characterManager.GetParty(i);

            for (int j = 0; j < playerCharacters.Length; j++)
            {
                PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, player.GetComponent<Carousel>().contentArea).GetComponent<PlayerPic>();
                pic.Initialize(characterManager.GetParty(i)[j].sprite);
            }
        }
    }

    protected virtual int GetPlayerCount()
    {
        return gameManager.isPvP ? 2 : 1; 
    }
}
