using System.Collections;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] public Enemy[] enemyList;

    [HideInInspector] public Enemy currentEnemy { private set; get; }

    public void SetEnemy(int enemyNo)
    {
        currentEnemy = enemyList[enemyNo];
    }
}