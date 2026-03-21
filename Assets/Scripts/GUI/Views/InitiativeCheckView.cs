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

        icps = new InitiativeCheckPlayer[2];

        container.gameObject.GetComponent<HorizontalLayoutGroup>().enabled = true;

        for (int i = 0; i < gameManager.players.Length; i++)
        {
            InitiativeCheckPlayer icp = Utility.Instance.CreateObject(initiativeCheckPlayerPrefab, container).GetComponent<InitiativeCheckPlayer>();
            Character partyLeader = gameManager.players[i].GetLeader();
            icp.Initialize(false, partyLeader.sprite, partyLeader.Morale, () => CheckAllDiceRolled());
            icps[i] = icp;
        }

        if (!gameManager.isPvP)
        {
            InitiativeCheckPlayer icp = Utility.Instance.CreateObject(initiativeCheckPlayerPrefab, container).GetComponent<InitiativeCheckPlayer>();
            Character enemy = enemyManager.currentEnemy;
            icp.Initialize(true, enemy.sprite, enemy.Morale);
            icps[1] = icp;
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
        for (int i = 0; i < (gameManager.isPvP ? icps.Length : gameManager.players.Length); i++)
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

        int startingPlayer = icps[0].GetInitiativeTotal() < icps[1].GetInitiativeTotal() ? 1 : 0;
        gameManager.initiativeCheckWinnerIndex = startingPlayer;
        for (int i = 0; i < icps.Length; i++)
            if (i != startingPlayer) icps[i].SetInactive();

        beforeRollView.SetActive(false);
        afterRollView.SetActive(true);

        AfterRoll(startingPlayer);
    }

    void AfterRoll(int startingPlayer)
    {
        UIManager.ActivateBackButton(false);

        if (!gameManager.isPvP && startingPlayer == 1) // enemy condition
        {
            turnOrderButton.enabled = false;
            deploymentButton.enabled = false;

            int randomChoice = Random.Range(0, 2);
            Button b = randomChoice == 0 ? turnOrderButton : deploymentButton;
            b.onClick.RemoveAllListeners();

            Utility.Instance.DoActionAfter(1f, delegate
            {
                b.gameObject.GetComponent<Animator>().enabled = true;
                Utility.Instance.DoActionAfter(0.6f, delegate
                {
                    icps[1].SetInactive();
                    Utility.Instance.DoActionAfter(0.5f, delegate
                    {
                        turnOrderButton.enabled = true;
                        deploymentButton.enabled = true;
                        icps[0].SetInactive(false);
                    });
                });
            });
        }
    }
}
