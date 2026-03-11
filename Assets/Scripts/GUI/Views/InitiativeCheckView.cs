using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitiativeCheckView : AView
{
    //? you'll delete them later
    public int playerMorale1 = 3;
    public int playerMorale2 = 4;

    [SerializeField] InitiativeCheckPlayer[] players;
    [SerializeField] GameObject beforeRollView;
    [SerializeField] GameObject afterRollView;

    public override void Initialize()
    {
        beforeRollView.SetActive(true);
        afterRollView.SetActive(false);

        for (int i = 0; i < players.Length; i++)
            players[i].Initialize(() => CheckAllDiceRolled());
    }

    bool CheckAllDiceRolled()
    {
        for (int i = 0; i < players.Length; i++)
        {
            if (!players[i].dice.IsRolled())
                return false;
        }
        DecideWhoStartsFirst();
        return true;
    }

    void DecideWhoStartsFirst()
    {
        int startingPlayer = players[0].dice.GetResult() + playerMorale1 < players[1].dice.GetResult() + playerMorale2 ? 1 : 0;
        for (int i = 0; i < players.Length; i++)
            if (i != startingPlayer) players[i].SetInactive();

        beforeRollView.SetActive(false);
        afterRollView.SetActive(true);
    }
}
