using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Alchemy.Editor;
using Alchemy.Serialization;

[AlchemySerialize]
public partial class CharacterManager : MonoBehaviour
{
    [AlchemySerializeField, NonSerialized]
    List<List<Character>> tutorialCharacters;

    //? will be depreciated (taking them to each player)
    List<Character> player1Characters;
    List<Character> player2Characters;

    Character player1Leader;
    Character player2Leader;

    [AlchemySerializeField, NonSerialized] Dictionary<Faction, List<Character>> characterDictionary = new();
    [AlchemySerializeField, NonSerialized] Dictionary<Faction, Sprite> factionPics = new();

    //? will be depreciated
    public void SetCharacters(GameManager gameManager)
    {
        if (gameManager.isTutorial)
        {
            player1Characters = new List<Character>(tutorialCharacters[0]);
            player2Characters = new List<Character>(tutorialCharacters[1]);
            player1Leader = tutorialCharacters[0][0];
            player2Leader = tutorialCharacters[1][0];
        }
        else
        {
            player1Characters = new List<Character>();
            if (gameManager.isPvP)
            {
                player2Characters = new List<Character>();
            }
        }
    }

    public List<Character> GetTutorialCharacters(int playerIndex)
    {
        return tutorialCharacters[playerIndex];
    }
  
    public void AddToParty(int playerIndex, Character newCh)
    {
        switch (playerIndex)
        {
            case 0:
                player1Characters.Add(newCh);
                break;
            case 1:
                player2Characters.Add(newCh);
                break;
        }
    }

    public void SelectLeader(int playerIndex, int leaderIndex)
    {
        switch (playerIndex)
        {
            case 0:
                player1Leader = player1Characters[leaderIndex];
                break;
            case 1:
                player2Leader = player2Characters[leaderIndex];
                break;
        }
    }

    public Character GetPartyLeader(int playerIndex)
    {
        switch (playerIndex)
        {
            case 0:
                return player1Leader;
            case 1:
                return player2Leader;
        }
        
        return null;
    }

    public Character[] GetParty(int playerIndex)
    {
        switch (playerIndex)
        {
            case 0:
                return player1Characters.ToArray();
            case 1:
                return player2Characters.ToArray();
        }
        return null;
    }

    public Character[] GetFactionCharacters(Faction faction)
    {
        return characterDictionary[faction].ToArray();
    }

    public Dictionary<Faction, Sprite> GetFactionsWithSprites()
    {
        return factionPics;
    }

    public enum Faction
    {
        SandKingdom,
        EmpireofSoga,
        CoalitionofThenion,
        HelianLeague,
        Neutral,
    }
}