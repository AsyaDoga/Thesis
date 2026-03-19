using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChooseDeploymentView : AView
{
    [SerializeField] Button[] zoneButtons;
    public override void Initialize()
    {
        for (int i = 0; i < zoneButtons.Length; i++){ int a = i;

            zoneButtons[i].onClick.RemoveAllListeners();
            zoneButtons[i].onClick.AddListener(delegate
            {
                if (UIManager.GetPrevView() == UIManager.GetView<ChangePlayerView>())
                {
                    UIManager.ShowNext();
                    gameManager.players[gameManager.initiativeCheckWinnerIndex == 0 ? 1 : 0].SetDeploymentArea(a);
                }
                else
                {
                    UIManager.Show(UIManager.GetView<ChangePlayerView>(), false, true);
                    gameManager.players[gameManager.initiativeCheckWinnerIndex].SetDeploymentArea(a);
                }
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
