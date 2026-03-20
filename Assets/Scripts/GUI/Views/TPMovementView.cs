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
        // TODO add run/walk actions to the active player
        walkButton.onClick.RemoveAllListeners();
        walkButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPReactionView>(), false, true));

        idleButton.onClick.RemoveAllListeners();
        idleButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPReactionView>(), false, true));

        runButton.onClick.RemoveAllListeners();
        runButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPReactionView>(), false, true));
    }

    protected override Character GetCurrentPlayer()
    {
        return gameManager.players[gameManager.activePlayerIndex].GetLeader();
    }
}
