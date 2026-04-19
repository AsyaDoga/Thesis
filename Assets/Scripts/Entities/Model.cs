using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Model 
{
    public int index;
    public Character character { private set; get; }
    public Weapon chosenWeapon { private set; get; }
    public PlayerAction action { protected set; get; }

    public State state { private set; get; }

    public int HP { private set; get; }
    public int wounds { private set; get; }

    public int strikeValue;

    public int friendlyFireIndex;

    public bool isActivated {  private set; get; }

    public int currentActivationPoints { private set; get; }
    public void SetActivated(bool activated) { isActivated = activated; }
    public void SetWeapon(Weapon weapon) { chosenWeapon = weapon; }
    public void SetAction(PlayerAction action) { this.action = action; friendlyFireIndex = -1; }
    public void SetState(State newState) { state = newState; }

    public Model(Character character, int index)
    {
        this.character = character;
        this.index = index;
        ResetActivationPoints();
        wounds = 0;
        HP = character.HP;
        friendlyFireIndex = 0;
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
    public enum PlayerAction
    {
        None,
        Assist,
        Dodge,
        Attack,
        Deathblow,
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