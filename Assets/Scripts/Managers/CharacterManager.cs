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

    [AlchemySerializeField, NonSerialized] Dictionary<Faction, List<Character>> characterDictionary = new();
    [AlchemySerializeField, NonSerialized] Dictionary<Faction, Sprite> factionPics = new();


    public List<Character> GetTutorialCharacters(int playerIndex)
    {
        return tutorialCharacters[playerIndex];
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
        EmpireofSoga,
        HelianLeague,
        CoalitionofThenion,
        SandKingdom,
        Neutral,
    }
}