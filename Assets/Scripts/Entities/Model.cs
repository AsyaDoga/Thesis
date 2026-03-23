using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Model 
{
    public Character character { private set; get; }
    public Weapon chosenWeapon { private set; get; }

    public Model(Character character)
    {
        this.character = character;
    }
    public void SetWeapon(Weapon weapon)
    {
        chosenWeapon = weapon;
    }
}