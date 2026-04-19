using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TPDeathblowView2 : ViewWithPic
{
    [Header("Buttons")]
    [SerializeField] Button yesBtn;
    [SerializeField] Button noBtn;

    public override void Initialize()
    {
        yesBtn.onClick.RemoveAllListeners();
        yesBtn.onClick.AddListener(CheckForNextScreen);

        noBtn.onClick.RemoveAllListeners();
        noBtn.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPDeathblowView>()));

    }

    public override void DoShow(object args)
    {
        base.DoShow(args);
        UIManager.ActivateBackButton(false);
    }
    protected override Player GetCurrentPlayer()
    {
        int index = gameManager.isReacting ? GetReactivePlayerIndex() : GetActivePlayerIndex();
        return gameManager.players[index];
    }
}
