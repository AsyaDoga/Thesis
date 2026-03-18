using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartySelectionView : PartySelectionTutorialView
{
    protected override Character[] GetCharactersToShow(int playerIndex)
    {
       // Character[] characters = characterManager.GetFactionCharacters()
        return characterManager.GetParty(playerIndex);
    }
}
