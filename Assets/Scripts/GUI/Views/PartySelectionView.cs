using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartySelectionView : PartySelectionTutorialView
{
    protected override Character[] GetCharactersToShow(int playerIndex)
    {
        return characterManager.GetFactionCharacters(gameManager.players[playerIndex].faction);
    }

    protected override Sprite GetSprite(int playerIndex, int spriteIndex)
    {
        return GetCharactersToShow(playerIndex)[spriteIndex].sprite;
    }
}
