using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Enemy")]

public class Enemy : Character
{
    [SerializeField] public Target targetPriority;
    [SerializeReference] public List<CharacterAction> activeActions;

    public enum Target
    {
        Activated,
        Closest,
        LowestHP,
    }
}

