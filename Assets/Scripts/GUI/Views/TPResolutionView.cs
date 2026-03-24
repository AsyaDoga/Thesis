using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class TPResolutionView : AView
{
    [SerializeField] GameObject dice20Prefab;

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

        switch (activePlayer.action)
        {
            case Player.PlayerAction.Attack:
                PerformAttack(activePlayer, reactivePlayer);        
                break;
            case Player.PlayerAction.Assist:
                break;
        }
        switch (reactivePlayer.action)
        {
            case Player.PlayerAction.Attack:
                PerformAttack(reactivePlayer, activePlayer, true);          
                break;
            case Player.PlayerAction.Assist:
                break;
        }
    }
    bool PerformDodge(Player player, Model dodgingModel, bool inLoS)
    {
        Dice dice = new Dice();
        dice.Initialize(false);
        if (dice.GetResult() <= dodgingModel.character.Agility / (inLoS ? 2 : 1) )
            return true;
        return false;
    }

    void PerformAttack(Player attackingPlayer, Player defendingPlayer, bool skipConfrontation = false)
    {
        bool inLoS = true; // TODO
        bool isCorrectTarget = defendingPlayer.activeCharacterIndex == attackingPlayer.relatedCharacterIndex;

        if (!skipConfrontation && isCorrectTarget &&
            defendingPlayer.action == Player.PlayerAction.Attack)
        {
            List<Hit> defendingHits = CalculateHits(attackingPlayer, attackingPlayer.GetActiveModel(), defendingPlayer.party[attackingPlayer.relatedCharacterIndex]);
            PerformConfrontation(attackingPlayer, defendingPlayer);
            return;
        }

        List<Hit> hits = CalculateHits(attackingPlayer, attackingPlayer.GetActiveModel(), defendingPlayer.party[attackingPlayer.relatedCharacterIndex]);
 
        foreach (Hit h in hits)
        {
            bool dodged = false;
            if (!h.isCritical && isCorrectTarget &&
                defendingPlayer.action == Player.PlayerAction.Dodge)
                dodged = PerformDodge(defendingPlayer, defendingPlayer.GetActiveModel(), inLoS);
            if (h.isCritical || !dodged)
                ApplyDamage(attackingPlayer.GetActiveModel().chosenWeapon.Power.Calculate(attackingPlayer.GetActiveModel().character.Agility), defendingPlayer.GetActiveModel());
        }  
    }


    List<Hit> CalculateHits(Player player, Model attackingModel, Model attackedModel)
    {
        List<Hit> hitList = new List<Hit>();
             
        //attack rolls
        for (int i = 0; i < attackingModel.strikeValue; i++)
        {
            Dice20 dice = Utility.Instance.CreateObject(dice20Prefab, this.transform).GetComponent<Dice20>();
            dice.Initialize(false);
            bool isAttackSuccesful = dice.GetResult() <= (player == gameManager.players[gameManager.activePlayerIndex] ? attackingModel.character.Offense : attackingModel.character.Defense);
            if (isAttackSuccesful)
            {
                hitList.Add(new Hit { isCritical = dice.GetResult() == 1});
            }
        }
        
        return hitList;
    }

    void ApplyDamage( int weaponPower, Model attackedModel)
    {
        //damage roll
        
        Dice20 dice = Utility.Instance.CreateObject(dice20Prefab, this.transform).GetComponent<Dice20>();
        dice.Initialize(false);

        if (dice.GetResult() <= weaponPower - attackedModel.character.Armor)
            attackedModel.AddWound();
    }

    void PerformConfrontation(Player activePlayer, Player reactivePlayer)
    {
        List<Hit> hitListActive = new List<Hit>();

        for (int i = 0; i < activePlayer.GetActiveModel().strikeValue; i++)
        {
            Dice20 dice = Utility.Instance.CreateObject(dice20Prefab, this.transform).GetComponent<Dice20>();
            hitListActive.Add(new Hit { isCritical = dice.GetResult() == 1, value = dice.GetResult()});
        }
        Dice20 dice2 = Utility.Instance.CreateObject(dice20Prefab, this.transform).GetComponent<Dice20>();
        Hit reactiveHit = new Hit { isCritical = dice2.GetResult() == 1, value = dice2.GetResult() };

        foreach (Hit h in hitListActive)
        {
            if (h.isCritical)
            {
                reactiveHit.value = 0;
                continue; }
            if (reactiveHit.isCritical || reactiveHit.value >= h.value)
            {
                hitListActive.Remove(h);
                reactiveHit.value = 0;
            }
        }

        if (hitListActive.Count > 0)
            ApplyDamage(activePlayer.GetActiveModel().chosenWeapon.GetWeaponPower(activePlayer), reactivePlayer.GetActiveModel());
        else if (reactiveHit.value > 0)
            ApplyDamage(reactivePlayer.GetActiveModel().chosenWeapon.GetWeaponPower(reactivePlayer), activePlayer.GetActiveModel());
    }
    struct Hit
    {
        public bool isCritical ;
        public int value;
    }
}
