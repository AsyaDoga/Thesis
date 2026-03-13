using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChooseTurnOrderView : AView
{
    [SerializeField] PlayerPic[] playerPics;
    public override void Initialize()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        for (int i = 0; i < playerPics.Length; i++)
        {
            int a = i;
            playerPics[i].Initialize(characterManager.GetPartyLeader(i).sprite, () => PlayerPicClickAction(a));
        }
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);
        UIManager.ActivateBackButton(false);
    }

    void PlayerPicClickAction(int playerIndex)
    {
        Debug.Log(playerIndex);
        gameManager.startingPlayerIndex = playerIndex;
        gameManager.activePlayerIndex = playerIndex;

        if (UIManager.GetPrevView() == UIManager.GetView<ChangePlayerView>())
            UIManager.ShowNext();
        else
            UIManager.Show(UIManager.GetView<ChangePlayerView>(), false, true);
    }
}
