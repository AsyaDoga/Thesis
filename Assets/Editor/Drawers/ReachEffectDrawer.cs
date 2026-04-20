using UnityEngine;
using UnityEditor;
using System;

[CustomPropertyDrawer(typeof(Reach), true)]
public class ReachEffectDrawer : Drawer
{
    public override Type GetTypeOfDrawer()
    {
        return typeof(Reach);
    }
}