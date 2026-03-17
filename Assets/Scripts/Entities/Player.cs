using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] Character[] characters;
    int leaderIndex;

    PlayerAction reaction;
    PlayerAction action;

    enum PlayerAction
    {
        Assist,
        Dodge,
        Attack,
    }
}