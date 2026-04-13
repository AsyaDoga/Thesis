using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Character")]

public class Character : ScriptableObject
{
    public Sprite sprite;
    public Role[] roles;
    public Size size;
    public int Stamina;
    public int Speed;
    public int Offense;
    public int Defense;
    public int Accuracy;
    public int Intellect;
    public int Agility;
    public int Toughness;
    public int Armor;
    public int HP;
    public int Morale;
    public Weapon[] weapons;
    public enum Role
    {
        CREATURE,
        WARRIOR,
        ARMSMASTER,
        MYSTIC,
        MARKSMAN,
        BERSERKER,
        MAGE,
        SORCERER,
        SUMMONER,
        WIZARD,
        ARTIFICER,
        ENCHANTER,
        SOLDIER,
        VITALIST,
        RANGER,
        SENTINEL,
        ROGUE,
        ASSASSIN,
    }
    public enum Size
    {
        SMALL,
        MEDIUM,
        LARGE,
        HUGE,
        GIGANTIC,
        COLOSSAL,
    }
}
