using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartySelectionView : PartySelectionTutorialView
{
    protected override Character[] GetCharactersToShow(int playerIndex)
    {
        return characterManager.GetParty(playerIndex);
    }

    protected override int GetPlayerCount()
    {
        return gameManager.isPvP ? 2 : 1; 
    }
}
