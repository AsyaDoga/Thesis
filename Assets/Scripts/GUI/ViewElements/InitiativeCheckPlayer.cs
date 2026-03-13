using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InitiativeCheckPlayer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI moraleObj;
    [SerializeField] PlayerPic playerPic;

    public Dice dice;

    private int morale;

    public void Initialize(Sprite sprite, int morale, System.Action action = null)
    {
        this.morale = morale;
        moraleObj.text = "+ Morale: " + morale;
        dice.Initialize(action);
        playerPic.Initialize(sprite);
    }

    public void SetInactive()
    {
        gameObject.SetActive(false);
    }

    public int GetInitiativeTotal()
    {
        return dice.GetResult() + morale;
    }
}
