using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartySelectionTutorialView : CarouselView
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
            Character[] playerCharacters = GetCharactersToShow(i);
            player.GetComponent<Carousel>().SetText("Player " + (i + 1));

            for (int j = 0; j < playerCharacters.Length; j++)
            {
                PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, player.GetComponent<Carousel>().contentArea).GetComponent<PlayerPic>();
                pic.Initialize(GetSprite(i, j)); //? issue getParty
            }
        }
    }

    protected virtual Character[] GetCharactersToShow(int playerIndex)
    {
        return characterManager.GetParty(playerIndex);
    }
    protected virtual Sprite GetSprite(int playerIndex, int spriteIndex)
    {
        return characterManager.GetParty(playerIndex)[spriteIndex].sprite;
    }
}
