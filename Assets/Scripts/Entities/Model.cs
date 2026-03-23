using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Model 
{
    public Character character { private set; get; }
    public Weapon chosenWeapon { private set; get; }

    public int currentActivationPoints { private set; get; }


    public Model(Character character)
    {
        this.character = character;
        ResetActivationPoints();
    }
    public void SetWeapon(Weapon weapon)
    {
        chosenWeapon = weapon;
    }

    public void ResetActivationPoints()
    {
        currentActivationPoints = character.Stamina;
    }
    public void ChangeActivationPoints(int change)
    {
        currentActivationPoints += change;
    }
}