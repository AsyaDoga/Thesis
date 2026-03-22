using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChooseTurnOrderView : AView
{
    [SerializeField] Transform container;

    public override void Initialize()
    {
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);
        UIManager.ActivateBackButton(false);

        for (int i = 0; i < gameManager.players.Length; i++)
        {
            int a = i;
            PlayerPic pp = Utility.Instance.CreateObject(playerPicPrefab, container).GetComponent<PlayerPic>();
            pp.Initialize(gameManager.players[i].GetLeader().character.sprite, () => PlayerPicClickAction(a));
        }
    }
                                 
    void PlayerPicClickAction(int playerIndex)
    {
        gameManager.startingPlayerIndex = playerIndex;
        gameManager.activePlayerIndex = playerIndex;

        if (UIManager.GetPrevView() == UIManager.GetView<ChangePlayerView>())
            UIManager.ShowNext();
        else
        {
            if (gameManager.isPvP)
                UIManager.Show(UIManager.GetView<ChangePlayerView>(), false, true);
            else
            {
                if (gameManager.IsCurrentPlayerEnemy())
                    UIManager.Show(UIManager.GetView<UpkeepPhaseView>(), false, true);
                else
                    UIManager.Show(UIManager.GetView<StrategicPhaseView>(), false, true);
            }
        }
    }
}
