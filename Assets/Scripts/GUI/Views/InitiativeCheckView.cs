using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InitiativeCheckView : AView
{
    [SerializeField] InitiativeCheckPlayer[] players;
    [SerializeField] GameObject beforeRollView;
    [SerializeField] GameObject afterRollView;
    [SerializeField] Button turnOrderButton;
    [SerializeField] Button deploymentButton;

    public override void Initialize()
    {
        beforeRollView.SetActive(true);
        afterRollView.SetActive(false);

        turnOrderButton.onClick.RemoveAllListeners();
        turnOrderButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<ChooseTurnOrderView>(), false, true));

        deploymentButton.onClick.RemoveAllListeners();
        deploymentButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<ChooseDeploymentView>(), false, true));

        for (int i = 0; i < players.Length; i++)
        {
            Character partyLeader = characterManager.GetPartyLeader(i);
            players[i].Initialize(partyLeader.sprite, partyLeader.Morale, () => CheckAllDiceRolled());
        }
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
