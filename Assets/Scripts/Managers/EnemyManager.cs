using System.Collections;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public void DoStateAction(EnemyState enemyState)
    {
        switch (enemyState)
        {
            case EnemyState.Idle:
                break;
            case EnemyState.WalkIntoBaseContact:
                WalkIntoBaseContact();
                break;
            case EnemyState.MeleeAttack:
                MeleeAttack();
                break;
            case EnemyState.RunTowardsEnemy:
                RunTowardsEnemy();
                break;
            case EnemyState.RunTowardsClosest:
                RunTowardsClosest();
                break;
            case EnemyState.Dodge:
                Dodge();
                break;
            case EnemyState.MoveTowardsAttacker:
                MoveTowardsAttacker();
                break;
        }
    }

    void WalkIntoBaseContact()
    {

    }
    void MeleeAttack()
    {

    }
    void RunTowardsEnemy()
    {

    }
    void RunTowardsClosest()
    {

    }
    void Dodge()
    {

    }
    void MoveTowardsAttacker()
    {

    }
    
    public enum EnemyState
    {
        Idle,
        WalkIntoBaseContact,
        MeleeAttack,
        RunTowardsEnemy,
        RunTowardsClosest,
        Dodge,
        MoveTowardsAttacker,
    } 
}