using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : Player
{
    private EnemyManager.EnemyState state;

    public EnemyAI(Character character)
    {
        party = new List<Model> { new Model(character)};

        leaderIndex = 0;

        Initialize();
    }
}

