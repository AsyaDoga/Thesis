using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [HideInInspector] public CharacterManager.Faction faction { private set; get; }
    [HideInInspector] public List<Character> party { private set; get; }
    
    int leaderIndex;
    int deploymentArea;
    int activeModelIndex;

    PlayerAction reaction;
    PlayerAction action;

    public Player()
    {
        party = new List<Character>();
    }

    public Player(List<Character> party)
    {
        this.party = party;

        leaderIndex = 0;
    }

    public void SetFaction(CharacterManager.Faction faction)
    {
        this.faction = faction;
    }
    public void SetLeader(int leaderIndex)
    {
        this.leaderIndex = leaderIndex;
    }
    public void SetDeploymentArea(int areaIndex)
    {
        deploymentArea = areaIndex;
        deploymentArea = areaIndex;
    }
    public void AddCharacter(Character character)
    {
        if (party == null) party = new List<Character>();

        party.Add(character);
    }
    public void RemoveCharacter(Character character)
    {
        party.Remove(character);
    }
    public Character GetLeader()
    {
        return party[leaderIndex];
    }
    public Character GetActiveModel()
    {
        return party[activeModelIndex];
    }
    public void SetActiveModel(int index)
    {
        activeModelIndex = index;
    }
    enum PlayerAction
    {
        Assist,
        Dodge,
        Attack,
    }
}