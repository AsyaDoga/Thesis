using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TPMovementView : ViewWithPic
{
    [SerializeField] Button walkButton;
    [SerializeField] Button idleButton;
    [SerializeField] Button runButton;

    public override void Initialize()
    {
        walkButton.onClick.RemoveAllListeners();
        walkButton.onClick.AddListener(() => ButtonAction(Player.PlayerMovement.Walk));

        idleButton.onClick.RemoveAllListeners();
        idleButton.onClick.AddListener(() => ButtonAction(Player.PlayerMovement.Idle));

        runButton.onClick.RemoveAllListeners();
        runButton.onClick.AddListener(() => ButtonAction(Player.PlayerMovement.Run));
    }

    protected override Character GetCurrentPlayer()
    {
        return gameManager.players[GetActivePlayerIndex()].GetLeader();
    }

    void ButtonAction(Player.PlayerMovement movement)
    {
        UIManager.Show(!gameManager.isPvP && !gameManager.IsCurrentPlayerEnemy() ? UIManager.GetView<TPActionView>() : UIManager.GetView<TPReactionView>(), false, true);
        gameManager.players[GetActivePlayerIndex()].SetMovement(movement);
    }
}
