using UnityEngine;
using UnityEditor;
using System;

[CustomPropertyDrawer(typeof(Power), true)]
public class PowerEffectDrawer : Drawer
{
    public override Type GetTypeOfDrawer()
    {
        return typeof(Power);
    }
}