using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Enemy")]

public class Enemy : Character
{
    [SerializeField] public Target targetPriorityActive;
    [SerializeField] public Target targetPriorityReactive;
    [SerializeReference] public EnemyBehaviour behaviour;


    public enum Target
    {
        Activated,
        Closest,
        Farthest,
        LowestHP,
    }
}

