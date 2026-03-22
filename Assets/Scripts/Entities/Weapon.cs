using NUnit.Framework.Internal;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Weapon")]

public class Weapon : ScriptableObject
{
    public int Power;
    public int Reach;
    [SerializeReference] public Strike strikeType;
    public WeaponType type;
    public int Qty;
    public int Weight;

    public enum WeaponType
    {
        Melee,
        Ranged
    }

}

[Serializable]
public abstract class Strike
{
    public abstract int Calculate(int val);
}

[Serializable]
class SumStrike : Strike
{
    public int amount;
    public override int Calculate(int sta) { return sta + amount; }
}
[Serializable]
class NumberStrike : Strike
{
    public int amount;
    public override int Calculate(int sta) { return amount; }
}