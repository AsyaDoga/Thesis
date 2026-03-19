using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InitiativeCheckView : AView
{
    [SerializeField] GameObject initiativeCheckPlayerPrefab;
    [SerializeField] Transform container;
    [SerializeField] GameObject beforeRollView;
    [SerializeField] GameObject afterRollView;
    [SerializeField] Button turnOrderButton;
    [SerializeField] Button deploymentButton;

    InitiativeCheckPlayer[] icps;

    public override void Initialize()
    {
        beforeRollView.SetActive(true);
        afterRollView.SetActive(false);

        turnOrderButton.onClick.RemoveAllListeners();
        turnOrderButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<ChooseTurnOrderView>(), false, true));

        deploymentButton.onClick.RemoveAllListeners();
        deploymentButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<ChooseDeploymentView>(), false, true));  
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);

        icps = new InitiativeCheckPlayer[gameManager.players.Length];

        container.gameObject.GetComponent<HorizontalLayoutGroup>().enabled = true;

        for (int i = 0; i < gameManager.players.Length; i++)
        {
            InitiativeCheckPlayer icp = Utility.Instance.CreateObject(initiativeCheckPlayerPrefab, container).GetComponent<InitiativeCheckPlayer>();
            Character partyLeader = gameManager.players[i].GetLeader();
            icp.Initialize(partyLeader.sprite, partyLeader.Morale, () => CheckAllDiceRolled());
            icps[i] = icp;
        }
    }

    public override void DoHide()
    {
        base.DoHide();

        Initialize();

        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
    }

    bool CheckAllDiceRolled()
    {
        for (int i = 0; i < icps.Length; i++)
        {
            if (!icps[i].dice.IsRolled())
                return false;
        }
        DecideWhoStartsFirst();
        return true;
    }

    void DecideWhoStartsFirst()
    {
        container.gameObject.GetComponent<HorizontalLayoutGroup>().enabled = false;
        if (icps.Length > 1)
        {
            int startingPlayer = icps[0].GetInitiativeTotal() < icps[1].GetInitiativeTotal() ? 1 : 0;
            gameManager.initiativeCheckWinnerIndex = startingPlayer;
            for (int i = 0; i < icps.Length; i++)
                if (i != startingPlayer) icps[i].SetInactive();
        }
        else
        {
            // TODO include enemy init check here
        }

        beforeRollView.SetActive(false);
        afterRollView.SetActive(true);
        UIManager.ActivateBackButton(false);
    }
}
