using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Alchemy.Editor;
using Alchemy.Serialization;

[AlchemySerialize]
public partial class CharacterManager : MonoBehaviour
{
    [SerializeField] Character[] tutorialStartCharacters1;
    [SerializeField] Character[] tutorialStartCharacters2;

    List<Character> player1Characters;
    List<Character> player2Characters;

    Character player1Leader;
    Character player2Leader;

    [AlchemySerializeField, NonSerialized] Dictionary<Faction, List<Character>> characterDictionary = new();
    [AlchemySerializeField, NonSerialized] Dictionary<Faction, Sprite> factionPics = new();


    public void SetCharacters(GameManager gameManager)
    {
        if (gameManager.isTutorial)
        {
            player1Characters = new List<Character>(tutorialStartCharacters1);
            player2Characters = new List<Character>(tutorialStartCharacters2);
            player1Leader = tutorialStartCharacters1[0];
            player2Leader = tutorialStartCharacters2[0];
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