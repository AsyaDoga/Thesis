using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InitiativeCheckPlayer : MonoBehaviour
{
    //? you'll delete them later
    public int morale = 3;

    [SerializeField] TextMeshProUGUI moraleObj;
    public Dice dice;

    public void Initialize(System.Action action = null)
    {
        moraleObj.text = "+ Morale: " + morale;
        dice.Initialize(action);
    }

    public void SetInactive()
    {
        gameObject.SetActive(false);
    }
}
