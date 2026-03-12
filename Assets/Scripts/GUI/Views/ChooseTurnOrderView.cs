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
            playerPics[i].Initialize(() => PlayerPicClickAction(i));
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
        gameManager.startingPlayerIndex = playerIndex;
        if (UIManager.GetPrevView() == UIManager.GetView<ChangePlayerView>())
            UIManager.ShowNext();
        else
            UIManager.Show(UIManager.GetView<ChangePlayerView>(), false, true);
    }
}
