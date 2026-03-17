using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Enemy")]

public class Enemy : ScriptableObject
{
    [SerializeField] Target targetPriority;
    [SerializeReference] public List<CharacterAction> activeActions;

    private EnemyManager.EnemyState state;

    enum Target
    {
        Activated,
        Closest,
        LowestHP,

    }
}

