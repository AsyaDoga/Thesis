using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpkeepPhaseView : AView
{
    [SerializeField] Transform container;
    [SerializeField] GameObject playerUI;
    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        for (int i = 0; i < gameManager.players.Length; i++)
        {
            UpkeepPhasePlayer upp = Utility.Instance.CreateObject(playerUI, container).GetComponent<UpkeepPhasePlayer>();
            upp.Initialize(gameManager.players[i].GetLeader().sprite);
        }

        if (gameManager.IsCurrentPlayerEnemy())
        {
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPReactionView>(), false, true));
        }
    }

    public override void DoHide()
    {
        base.DoHide();

        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
    }
}
