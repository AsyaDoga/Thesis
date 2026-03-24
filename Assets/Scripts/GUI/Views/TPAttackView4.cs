using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TPAttackView4 : ViewWithPic
{
    [SerializeField] TextMeshProUGUI infoText;
    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.OverrideNextButton(() => UIManager.Show(gameManager.isReacting && gameManager.isPvP
            ? UIManager.GetView<TPActionView>() : UIManager.GetView<TPResolutionView>(), false, true));
        UIManager.ActivateBackButton(false);
        UIManager.ActivateNextButton(true);

        // TODO change the weapon index
        int sta = GetCurrentPlayer().GetActiveModel().character.Stamina;
        int strikeValue = gameManager.isReacting ? 1 : GetCurrentPlayer().GetActiveModel().character.weapons[0].strike.Calculate(sta);
        GetCurrentPlayer().GetActiveModel().strikeValue = strikeValue;

        infoText.text = "Your strike value will be " + strikeValue; 
    }

    protected override Player GetCurrentPlayer()
    {
        int index = gameManager.isReacting ? GetReactivePlayerIndex() : GetActivePlayerIndex();
        return gameManager.players[index];
    }
}
