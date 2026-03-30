using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TPResolutionEndView : AView
{
    [SerializeField] GameObject[] resultViews;
    [SerializeField] Button yesBtn;
    [SerializeField] Button noBtn;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] PlayerPic playerPic;

    public override void Initialize()
    {
        yesBtn.onClick.RemoveAllListeners();
        yesBtn.onClick.AddListener(delegate
        {
            UIManager.Show(UIManager.GetView<TPActivationView>());
        });

        noBtn.onClick.RemoveAllListeners();
        noBtn.onClick.AddListener(delegate
        {
            UIManager.Show(UIManager.GetView<EndPhaseView>());
        });
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        int totalActivationPoints = 0;

        foreach (Model m in gameManager.players[gameManager.activePlayerIndex].party)
            totalActivationPoints += m.currentActivationPoints;

        text.text = string.Format(text.text, totalActivationPoints);
        bool noActivationPoints = totalActivationPoints <= 0;
        resultViews[0].SetActive(noActivationPoints);
        resultViews[1].SetActive(!noActivationPoints);
        UIManager.ActivateBackButton(false);
        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<EndPhaseView>()));
        UIManager.ActivateNextButton(noActivationPoints);

        playerPic.Initialize(gameManager.players[gameManager.activePlayerIndex].GetActiveModel().character.sprite);
    }

    public override void DoHide()
    {
        base.DoHide();

        text.text = "You have {0} activation tokens left. Do you want to \nkeep playing?";
    }

}
