using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [HideInInspector] public CharacterManager.Faction faction { private set; get; }
    Character[] characters;
    int leaderIndex;

    PlayerAction reaction;
    PlayerAction action;

    public void SetFaction(CharacterManager.Faction faction)
    {
        this.faction = faction;
    }

    enum PlayerAction
    {
        Assist,
        Dodge,
        Attack,
    }
}