using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResolutionDiceElement : MonoBehaviour
{
    [SerializeField] GameObject dice20Prefab;
    [SerializeField] PlayerPic playerPic;
    [SerializeField] Transform diceContainer;

    Dice20[] diceList;
    public void Initialize(Sprite sprite, int numberOfDice, Action afterAction, bool auto = false)
    {
        Utility.Instance.CleanUp(diceContainer);
        playerPic.Initialize(sprite);

        diceList = new Dice20[numberOfDice];
        for(int i = 0; i < numberOfDice; i++)
        {
            Dice20 dice = Utility.Instance.CreateObject(dice20Prefab, diceContainer).GetComponent<Dice20>();
            dice.Initialize(auto, () => CheckAllDiceRolled(afterAction));
            diceList[i] = dice;
        }
    }

    public Dice[] GetDice()
    {
        return diceList;
    }

    void CheckAllDiceRolled(Action afterAction)
    {
        foreach (Dice dice in diceList)
        {
            if (!dice.IsRolled())
                return;
        }
        afterAction();
    }
}
