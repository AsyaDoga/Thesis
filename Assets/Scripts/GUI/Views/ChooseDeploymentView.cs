using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChooseDeploymentView : AView
{
    [SerializeField] Button[] zoneButtons;
    public override void Initialize()
    {
        for (int i = 0; i < zoneButtons.Length; i++)
        {
            zoneButtons[i].onClick.RemoveAllListeners();
            zoneButtons[i].onClick.AddListener(delegate
            {
                // TODO save player deployment areas somewhere (not sure if it's necessary)
                if (UIManager.GetPrevView() == UIManager.GetView<ChangePlayerView>())
                    UIManager.ShowNext();
                else
                  UIManager.Show(UIManager.GetView<ChangePlayerView>(), false, true);
            });
        }
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);
        UIManager.ActivateBackButton(false);
    }
}
