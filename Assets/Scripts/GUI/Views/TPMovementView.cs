using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TPMovementView : ViewWithPic
{
    [SerializeField] Button walkButton;
    [SerializeField] Button idleButton;
    [SerializeField] Button runButton;
    [SerializeField] GameObject buttons;
    [SerializeField] GameObject text;
    [SerializeField] public Transform container;
    [SerializeField] public GameObject questionElementPrefab;

    public override void Initialize()
    {
        walkButton.onClick.RemoveAllListeners();
        walkButton.onClick.AddListener(() => ButtonAction(Player.PlayerMovement.Walk));

        idleButton.onClick.RemoveAllListeners();
        idleButton.onClick.AddListener(() => ButtonAction(Player.PlayerMovement.Idle));

        runButton.onClick.RemoveAllListeners();
        runButton.onClick.AddListener(() => ButtonAction(Player.PlayerMovement.Run));
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        bool isEnemy = gameManager.IsCurrentPlayerEnemy();
        buttons.SetActive(!isEnemy);
        text.SetActive(!isEnemy);
        Utility.Instance.CleanUp(container);

        if (isEnemy)
        {
            Enemy enemy = (Enemy)(GetCurrentPlayer().GetActiveModel().character);
            enemy.behaviour.Move(this, (EnemyAI)GetCurrentPlayer(), gameManager.players[GetReactivePlayerIndex()], ButtonAction);
        }
    }
    protected override Player GetCurrentPlayer()
    {
        return gameManager.players[GetActivePlayerIndex()];
    }

    void ButtonAction()
    {
        if (gameManager.isPvP)
            UIManager.Show(UIManager.GetView<TPReactionView>());
        else
            UIManager.Show(gameManager.IsCurrentPlayerEnemy() ? UIManager.GetView<TPChooseClosestView>() : 
                                                                UIManager.GetView<TPActionView>());
    }
    void ButtonAction(Player.PlayerMovement movement)
    {
        ButtonAction();
        gameManager.players[GetActivePlayerIndex()].SetMovement(movement);
    }
}
