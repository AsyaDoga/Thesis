using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangePlayerView : AView
{
    [SerializeField] Button button;
    public override void Initialize()
    {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(NextPageAction);
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);
        UIManager.ActivateBackButton(false);
    }

    void NextPageAction()
    {
        switch(UIManager.GetPrevView())
        {
            case ChooseTurnOrderView:
                UIManager.Show(UIManager.GetView<ChooseDeploymentView>(), false, true);
                break;
            case ChooseDeploymentView:
                UIManager.Show(UIManager.GetView<ChooseTurnOrderView>(), false, true);
                break;

        }
    }
}
