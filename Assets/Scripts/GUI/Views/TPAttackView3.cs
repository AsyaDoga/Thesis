using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TPAttackView3 : ViewWithPic
{
    [Header ("Buttons")]
    [SerializeField] Button yesBtn;
    [SerializeField] Button noBtn;

    public override void Initialize()
    {
        yesBtn.onClick.RemoveAllListeners();
        yesBtn.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAttackView4>()));

        noBtn.onClick.RemoveAllListeners();
        noBtn.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAttackView2>()));
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);
        UIManager.ActivateBackButton(false);
    }

    protected override Character GetCurrentPlayer()
    {
        int index = gameManager.isReacting ? GetReactivePlayerIndex() : GetActivePlayerIndex();
        return gameManager.players[index].GetLeader();
    }
}
