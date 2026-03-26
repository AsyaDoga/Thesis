using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.UI;

public class TPAttackView3 : ViewWithPic
{
    [SerializeField] TextMeshProUGUI text;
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

        text.text += "Are you engaged with your enemy?\n Is the distance between you and your enemy less than " +
                    GetCurrentPlayer().GetActiveModel().chosenWeapon.Reach + "'' ?";
    }

    protected override Player GetCurrentPlayer()
    {
        int index = gameManager.isReacting ? GetReactivePlayerIndex() : GetActivePlayerIndex();
        return gameManager.players[index];
    }
}
