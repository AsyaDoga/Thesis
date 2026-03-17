using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartySelectionTutorialView : CarouselView
{
    public override void Initialize()
    {
        for (int i = 0; i < GetPlayerCount(); i++)
        {
            GameObject player = Utility.Instance.CreateObject(playerModelsPrefab, container);
            Character[] playerCharacters = GetCharactersToShow(i);

            for (int j = 0; j < playerCharacters.Length; j++)
            {
                PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, player.GetComponent<Carousel>().contentArea).GetComponent<PlayerPic>();
                pic.Initialize(characterManager.GetParty(i)[j].sprite);
            }
        }
    }

    protected virtual Character[] GetCharactersToShow(int playerIndex)
    {
        return characterManager.GetParty(playerIndex);
    }

    protected virtual int GetPlayerCount()
    {
        return 2;
    }
}
