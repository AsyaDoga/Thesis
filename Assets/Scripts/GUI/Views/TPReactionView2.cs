using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TPReactionView2 : ViewWithPic
{
    [Header ("Buttons")]
    [SerializeField] Button assistButton;
    [SerializeField] Button attackButton;
    [SerializeField] Button dodgeButton;
    public override void Initialize()
    {
        assistButton.onClick.RemoveAllListeners();
        assistButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAssistView>(), false, true));

        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAttackView1>(), false, true));

        dodgeButton.onClick.RemoveAllListeners();
        dodgeButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPDodgeView>(), false, true));
    }

    protected override Character GetCurrentPlayer()
    {
        int active = gameManager.activePlayerIndex == 0 ? 1 : 0;
        return gameManager.players[active].GetLeader();  
    }
}
