using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitiativeCheckView : AView
{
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

    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);
    }

    public override void DoHide()
    {
        base.DoHide();

        Initialize();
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
        int startingPlayer = players[0].GetInitiativeTotal() < players[1].GetInitiativeTotal() ? 1 : 0;
        for (int i = 0; i < players.Length; i++)
            if (i != startingPlayer) players[i].SetInactive();

        beforeRollView.SetActive(false);
        afterRollView.SetActive(true);
        UIManager.ActivateBackButton(false);
    }
}
