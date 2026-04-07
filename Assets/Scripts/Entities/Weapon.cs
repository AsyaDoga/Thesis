using NUnit.Framework.Internal;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Weapon")]

public class Weapon : ScriptableObject
{
    public WeaponType type;
    [SerializeReference] public Power Power;
    [SerializeReference] public Strike strike;
    public int Reach;
    public int Qty;
    public int Weight;

    public int GetWeaponPower(Player p)
    {
        return Power.Calculate(p.GetActiveModel().character.Agility);
    }

    public enum WeaponType
    {
        Melee,
        Ranged,
        RangedSpell,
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
[Serializable]
public abstract class Power
{
    public abstract int Calculate(int ag);
}

[Serializable]
class SumPower : Power
{
    public int amount;
    public override int Calculate(int ag) { return ag + amount; }
}
[Serializable]
class NumberPower : Power
{
    public int amount;
    public override int Calculate(int ag) { return amount; }
}