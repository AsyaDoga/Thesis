using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TPAttackView2 : AView
{
    [Header ("Buttons")]
    [SerializeField] Button meleeBtn;
    [SerializeField] Button rangedAttackBtn;

    public override void Initialize()
    {
        meleeBtn.onClick.RemoveAllListeners();
        meleeBtn.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAttackView3>()));

        rangedAttackBtn.onClick.RemoveAllListeners();
        rangedAttackBtn.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAttackView4>()));
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);
        UIManager.ActivateBackButton(false);
    }
}
