using UnityEngine;
using UnityEditor;
using System;

[CustomPropertyDrawer(typeof(EnemyBehaviour), true)]
public class EnemyBehaviourDrawer : Drawer
{
    public override Type GetTypeOfDrawer()
    {
        return typeof(EnemyBehaviour); 
    }
}