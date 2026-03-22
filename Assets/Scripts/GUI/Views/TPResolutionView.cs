using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPResolutionView : AView
{
    public override void Initialize()
    {
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateBackButton(false);

        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<EndPhaseView>()));
    }

    void Calculate()
    {
        Player activePlayer = gameManager.players[gameManager.activePlayerIndex];
        Player reactivePlayer = gameManager.players[gameManager.activePlayerIndex == 0 ? 1 : 0];

        bool inLoS = true; // TODO

        switch (activePlayer.action)
        {
            case Player.PlayerAction.Attack:
                int hit = PerformAttack(activePlayer, activePlayer.GetActiveModel(), reactivePlayer.party[activePlayer.relatedCharacterIndex]);
                if (reactivePlayer.action == Player.PlayerAction.Dodge && 
                    reactivePlayer.activeCharacterIndex == activePlayer.relatedCharacterIndex)
                {
                    PerformDodge(reactivePlayer, reactivePlayer.GetActiveModel(), inLoS, hit);
                }
               
                break;
            case Player.PlayerAction.Assist:
                break;
        }
        switch (reactivePlayer.action)
        {
            case Player.PlayerAction.Attack:
                int hit = PerformAttack(reactivePlayer, reactivePlayer.GetActiveModel(), activePlayer.party[reactivePlayer.relatedCharacterIndex]);
                if (activePlayer.action == Player.PlayerAction.Attack &&
                   activePlayer.activeCharacterIndex == reactivePlayer.relatedCharacterIndex)
                {
                    PerformDodge(activePlayer, activePlayer.GetActiveModel(), inLoS, hit);
                }
               
                break;
            case Player.PlayerAction.Assist:
                break;
        }
    }
    bool PerformDodge(Player player, Model dodgingModel, bool inLoS, int hit)
    {
        Dice dice = new Dice();
        dice.Initialize(false);
        if (hit != 1 && dice.GetResult() <= dodgingModel.character.Agility / (inLoS ? 2 : 1) )
            return true;
        return false;
    }
    int PerformAttack(Player player, Model attackingModel, Model attackedModel)
    {
        Dice dice = new Dice();
        dice.Initialize(false);

        return 1;
    }

}
