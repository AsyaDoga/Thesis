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
    [SerializeReference] public Reach Reach;
    public int Qty;
    public int Weight;
    public int Accuracy;

    public int GetWeaponPower(Player p)
    {
        return Power.Calculate(p.GetActiveModel().character.Toughness);
    }
    public int GetAccuracy(Player p, int distance)
    {
        int[] reach = Reach.Calculate();
        int accuracy = p.GetActiveModel().character.Accuracy;
        return reach.Length <= 1 ? accuracy:
                                  (distance <= reach[0] ? accuracy : 
                                                        (distance <= reach[1] ? accuracy - 6 : 100));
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
    public abstract int Calculate(int sta);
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
    public abstract int Calculate(int t);
}

[Serializable]
class SumPower : Power
{
    public int amount;
    public override int Calculate(int t) { return t + amount; }
}
[Serializable]
class NumberPower : Power
{
    public int amount;
    public override int Calculate(int t) { return amount; }
}
[Serializable]
public abstract class Reach
{    
    public abstract int[] Calculate();
}

[Serializable]
class NormalReach : Reach
{
    public int val;
    public override int[] Calculate() { return new int[] { val }; }
}
[Serializable]
class RangedReach : Reach
{
    public int val1;
    public int val2;
    public override int[] Calculate() { return new int[] { val1, val2 }; }
}