using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ModeSelectionView : AView
{
    [SerializeField] Button pvPModeBtn;
    [SerializeField] Button enemyModeBtn;

    public override void Initialize()
    {
        pvPModeBtn.onClick.RemoveAllListeners();
        pvPModeBtn.onClick.AddListener(delegate
        {
            gameManager.SetPlayers(2);
            UIManager.ShowNext();
        });

        enemyModeBtn.onClick.RemoveAllListeners();
        enemyModeBtn.onClick.AddListener(delegate
        {
            gameManager.SetPlayers(1);
            UIManager.ShowNext();
        });
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);
    }
}
