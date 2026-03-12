using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InitiativeCheckPlayer : MonoBehaviour
{
    [SerializeField] int playerIndex ;

    [SerializeField] TextMeshProUGUI moraleObj;
    public Dice dice;

    public void Initialize(System.Action action = null)
    {
        moraleObj.text = "+ Morale: " + GetMorale();
        dice.Initialize(action);
    }


    public void SetInactive()
    {
        gameObject.SetActive(false);
    }

    public int GetInitiativeTotal()
    {
        return dice.GetResult() + GetMorale();
    }

    int GetMorale()
    {
        return GameObject.Find("CharacterManager").GetComponent<CharacterManager>().GetPartyLeader(playerIndex).Morale;
    }
}
