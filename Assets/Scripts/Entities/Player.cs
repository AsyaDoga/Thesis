using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [HideInInspector] public CharacterManager.Faction faction { protected set; get; }
    [HideInInspector] public List<Character> party { protected set; get; }

    [HideInInspector] public PlayerAction action { protected set; get; }
    [HideInInspector] public PlayerMovement movement { protected set; get; }

    [HideInInspector] public int activeCharacterIndex { protected set; get; }
    [HideInInspector] public int relatedCharacterIndex { protected set; get; }

    protected int leaderIndex;
    protected int deploymentArea;

    public Player()
    {
        party = new List<Character>();
        ResetRound();
    }

    public Player(List<Character> party)
    {
        this.party = party;

        leaderIndex = 0;

        ResetRound();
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
        return party[activeCharacterIndex];
    }

    public void SetMovement(PlayerMovement movement)
    {
        this.movement = movement;
    }
    public void SetAction(PlayerAction action)
    {
        this.action = action;
    }

    public void SetActiveCharacter(int index)
    {
       activeCharacterIndex = index;
    }
    public void SetRelatedCharacter(int index)
    {
        relatedCharacterIndex = index;
    }
    public void ResetRound()
    {
        action = PlayerAction.None;
        activeCharacterIndex = -1;
        relatedCharacterIndex = -1;
    }

    public enum PlayerAction
    {
        None,
        Assist,
        Dodge,
        Attack,
    }
    public enum PlayerMovement
    {
        Idle,
        Walk,
        Run,
    }
}