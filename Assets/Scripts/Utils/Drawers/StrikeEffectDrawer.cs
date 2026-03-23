using UnityEngine;
using UnityEditor;
using System;

[CustomPropertyDrawer(typeof(Strike), true)]
public class StrikeEffectDrawer : Drawer
{
    public override Type GetTypeOfDrawer()
    {
        return typeof(Strike);
    }
}