using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InitiativeCheckPlayer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI moraleObj;
    [SerializeField] PlayerPic playerPic;

    public Dice20 dice;

    private int morale;

    public void Initialize(bool isEnemy, Sprite sprite, int morale, System.Action action = null)
    {
        this.morale = morale;
        moraleObj.text = "+ Morale: " + morale;
        dice.Initialize(isEnemy, action);
        playerPic.Initialize(sprite);
    }

    public void SetInactive(bool active = true)
    {
        gameObject.SetActive(!active);
    }


    public int GetInitiativeTotal()
    {
        return dice.GetResult() + morale;
    }
}
