using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TPMovementView : AView
{
    [SerializeField] PlayerPic currentPlayer;

    [SerializeField] Button walkButton;
    [SerializeField] Button idleButton;
    [SerializeField] Button runButton;

    public override void Initialize()
    {
        // TODO add run/walk actions to the active player
        walkButton.onClick.RemoveAllListeners();
        walkButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPReactionView>(), false, true));

        idleButton.onClick.RemoveAllListeners();
        idleButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPReactionView>(), false, true));

        runButton.onClick.RemoveAllListeners();
        runButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPReactionView>(), false, true));
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);

        currentPlayer.Initialize(gameManager.players[gameManager.activePlayerIndex].GetLeader().sprite);
    }
}
