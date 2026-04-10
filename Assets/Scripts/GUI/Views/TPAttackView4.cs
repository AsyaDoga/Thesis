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

        Player player = GetCurrentPlayer();

        if (gameManager.isReacting && gameManager.isPvP)
            UIManager.OverrideNextButton(() => UIManager.Show(player.CanStillReact() ? UIManager.GetView<TPReactionView>() :
                                                                                       UIManager.GetView<TPActionView>(), false, true));
        else
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPResolutionView>(), false, true));

        UIManager.ActivateBackButton(false);
        UIManager.ActivateNextButton(true);

        int sta = GetCurrentPlayer().GetActiveModel().character.Stamina;

        int strikeValue = gameManager.isReacting ? 1 : GetCurrentPlayer().GetActiveModel().chosenWeapon.strike.Calculate(sta);
        GetCurrentPlayer().GetActiveModel().strikeValue = strikeValue;

        infoText.text = "Your strike value will be " + strikeValue; 
    }

    protected override Player GetCurrentPlayer()
    {
        int index = gameManager.isReacting ? GetReactivePlayerIndex() : GetActivePlayerIndex();
        return gameManager.players[index];
    }
}
