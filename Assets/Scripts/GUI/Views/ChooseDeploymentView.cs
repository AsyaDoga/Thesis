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
                    if (gameManager.isPvP)
                    {
                        UIManager.Show(UIManager.GetView<ChangePlayerView>(), false, true);
                        gameManager.players[gameManager.initiativeCheckWinnerIndex].SetDeploymentArea(a);
                    }
                    else
                    {
                        gameManager.startingPlayerIndex = 1;
                        gameManager.activePlayerIndex = 1;
                        gameManager.players[0].SetDeploymentArea(a);
                        UIManager.Push(UIManager.GetView<ChangePlayerView>());
                        UIManager.Push(UIManager.GetView<ChooseTurnOrderView>());
                        UIManager.Show(UIManager.GetView<StrategicPhaseView>(), false, true);
                    }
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
