using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Model 
{
    public Character character { private set; get; }
    public Weapon chosenWeapon { private set; get; }
    public State state { private set; get; }

    public int HP { private set; get; }
    public int wounds { private set; get; }

    public int strikeValue;
    public int currentActivationPoints { private set; get; }


    public Model(Character character)
    {
        this.character = character;
        ResetActivationPoints();
        wounds = 0;
        HP = character.HP;
    }
    public void SetWeapon(Weapon weapon)
    {
        chosenWeapon = weapon;
    }

    public void ResetActivationPoints()
    {
        currentActivationPoints = state == State.INCAPACITATED ? 0 : character.Stamina;
    }
    public void ChangeActivationPoints(int change)
    {
        currentActivationPoints += change;
    }
    public State AddWound()
    {
        HP--;
        if (HP == 0)
            state = State.INCAPACITATED;
        else if (HP < 0)
            state = State.DEAD;
        return state;
    }

    public enum State
    {
        IDLE,
        ENGAGED,
        DEAD,
        PANICKED,
        INCAPACITATED,
    }
}