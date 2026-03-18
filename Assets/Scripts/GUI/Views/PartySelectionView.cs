using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PartySelectionView : PartySelectionTutorialView
{
    public override void DoShow(object args)
    {
        base.DoShow(args);
        UIManager.ActivateNextButton(false);
    }
    protected override Character[] GetCharactersToShow(int playerIndex)
    {
        return characterManager.GetFactionCharacters(gameManager.players[playerIndex].faction);
    }

    protected override Sprite GetSprite(int playerIndex, int spriteIndex)
    {
        return GetCharactersToShow(playerIndex)[spriteIndex].sprite;
    }

    protected override void ButtonAction(int playerIndex, Character character, GameObject player, PlayerPic pic)  
    {
        bool isAdding = player.GetComponent<Carousel>().HandleSelection(pic, true);
        CheckForNextScreen();

        if (isAdding) gameManager.players[playerIndex].AddCharacter(character);
        else gameManager.players[playerIndex].RemoveCharacter(character);
    }
}
