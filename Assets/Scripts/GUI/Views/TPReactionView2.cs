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
    [SerializeField] Button deathblowButton;
    public override void Initialize()
    {
        assistButton.onClick.RemoveAllListeners();
        assistButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAssistView>(), false, true));

        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAttackView1>(), false, true));

        dodgeButton.onClick.RemoveAllListeners();
        dodgeButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPDodgeView>(), false, true));

        deathblowButton.onClick.RemoveAllListeners();
        deathblowButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPDeathblowView>(), false, true));
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);
        assistButton.enabled = gameManager.players[GetActivePlayerIndex()].HasModelOtherThanCurrent() && 
                                !GetCurrentPlayer().IsActiveModelPanicked();
        attackButton.enabled = !GetCurrentPlayer().IsActiveModelPanicked();
    }

    protected override Player GetCurrentPlayer()
    {
        return gameManager.players[GetReactivePlayerIndex()];  
    }
}
