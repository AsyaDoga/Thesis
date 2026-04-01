using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
            int a = i;
            GameObject player = Utility.Instance.CreateObject(playerModelsPrefab, container);
            Character[] playerCharacters = GetCharactersToShow(i);
            if (gameManager.isPvP) player.GetComponent<Carousel>().SetText("Player " + (i + 1));

            for (int j = 0; j < playerCharacters.Length; j++)
            {
                int b = j;
                PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, player.GetComponent<Carousel>().contentArea).GetComponent<PlayerPic>();
                pic.Initialize(GetSprite(i, j), () => ButtonAction(a, playerCharacters[b], player, pic)); 
            }
        }
    }

    protected virtual Character[] GetCharactersToShow(int playerIndex)
    {
        return gameManager.characterManager.GetTutorialCharacters(playerIndex).ToArray();
    }
    protected virtual Sprite GetSprite(int playerIndex, int spriteIndex)
    {
        return gameManager.players[playerIndex].party[spriteIndex].character.sprite;
    }
    protected virtual void ButtonAction(int playerIndex, Character character, GameObject player, PlayerPic pic)
    {
    }
}
