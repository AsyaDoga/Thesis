using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyAI : Player
{
    [HideInInspector] public EnemyState state {  get; private set; }

    public EnemyAI(Character character)
    {
        Initialize();

        party = new List<Model> { new Model(character)};

        leaderIndex = 0;
        activeCharacterIndex = 0;

        state = EnemyState.Idle;
    }

    public override void ResetRound()
    {
        base.ResetRound();
        activeCharacterIndex = 0;
    }

    public void ChangeState(EnemyState newState)
    {
        state = newState;
    }

    public enum EnemyState
    {
        None,
        Idle,
        Deciding,
        WalkIntoBaseContact,
        MeleeAttack,
        RunTowardsX,
        RunTowardsClosest,
        Dodge,
        MoveTowardsAttacker, 
        Rotate,
    }
}