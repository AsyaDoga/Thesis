using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.Burst.CompilerServices;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class TPResolutionView : AView
{
    // TODO set text correctly
    [SerializeField] TextMeshProUGUI infoText;
    [SerializeField] GameObject diceElementPrefab;
    [SerializeField] Transform elementsContainer;

    State state;

    public override void Initialize()
    {
        infoText.text = "";
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateBackButton(false);

        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<EndPhaseView>()));

        state = State.IDLE;
        Calculate();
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
    bool PerformDodge(Model dodgingModel, bool inLoS)
    {
        CleanContainer();
        ResolutionDiceElement rde = Utility.Instance.CreateObject(diceElementPrefab, elementsContainer).GetComponent<ResolutionDiceElement>();
        rde.Initialize(dodgingModel.character.sprite, 1, delegate
        {
            state = State.DODGING_DONE;
        });
        if (rde.GetDice()[0].GetResult() <= dodgingModel.character.Agility / (inLoS ? 2 : 1) )
            return true;
        return false;
    }

    void PerformAttack(Player attackingPlayer, Player defendingPlayer, bool skipConfrontation = false)
    {
        bool inLoS = true; // TODO
        bool isCorrectTarget = defendingPlayer.activeCharacterIndex == attackingPlayer.relatedCharacterIndex;

        if (isCorrectTarget &&
            defendingPlayer.action == Player.PlayerAction.Attack)
        {
            if(!skipConfrontation)
                PerformConfrontation(attackingPlayer, defendingPlayer);
            return;
        }
      
        List<Hit> hits = CalculateHits(attackingPlayer, attackingPlayer.GetActiveModel());

        Utility.Instance.DoActionWaitUntil(() => state == State.CALCULATING_HIT_DONE, 
            delegate{
                foreach (Hit h in hits)
                {
                    bool dodged = false;
                    if (!h.isCritical && isCorrectTarget &&
                        defendingPlayer.action == Player.PlayerAction.Dodge)
                        dodged = PerformDodge(defendingPlayer.GetActiveModel(), inLoS);

                    if (dodged)
                    {
                        CleanContainer();
                        state = State.DODGING;
                        infoText.text = "Dodge is performed succesfully.";
                    }

                    Utility.Instance.DoActionWaitUntil(() => state == State.DODGING_DONE, delegate
                    {
                        if (h.isCritical || !dodged)
                            ApplyDamage(attackingPlayer.GetActiveModel().chosenWeapon.Power.Calculate(attackingPlayer.GetActiveModel().character.Agility), attackingPlayer.GetActiveModel(), defendingPlayer.GetActiveModel());
                    });       
                }
            });   
    }


    List<Hit> CalculateHits(Player player, Model attackingModel)
    {
        CleanContainer();
        state = State.CALCULATING_HIT;

        List<Hit> hitList = new List<Hit>();

        //attack rolls
        ResolutionDiceElement rde = Utility.Instance.CreateObject(diceElementPrefab, elementsContainer).GetComponent<ResolutionDiceElement>();
        rde.Initialize(attackingModel.character.sprite, attackingModel.strikeValue, delegate
        {
            state = State.CALCULATING_HIT_DONE;
        });
        Dice[] dice = rde.GetDice();

        for (int i = 0; i < dice.Length; i++)
        {           
            bool isAttackSuccesful = dice[i].GetResult() <= (player == gameManager.players[gameManager.activePlayerIndex] ? attackingModel.character.Offense : attackingModel.character.Defense);
            if (isAttackSuccesful)
            {
                hitList.Add(new Hit { isCritical = dice[i].GetResult() == 1});
            }
        }
        
        return hitList;
    }

    void ApplyDamage(int weaponPower, Model attackingModel, Model attackedModel)
    {
        CleanContainer();
        state = State.APPLYING_DAMAGE;

        //damage roll
        ResolutionDiceElement rde = Utility.Instance.CreateObject(diceElementPrefab, elementsContainer).GetComponent<ResolutionDiceElement>();
        rde.Initialize(attackingModel.character.sprite, 1, delegate
        {
            state = State.APPLYING_DAMAGE_DONE;
        });

        if (rde.GetDice()[0].GetResult() <= weaponPower - attackedModel.character.Armor)
            attackedModel.AddWound();
    }

    void PerformConfrontation(Player activePlayer, Player reactivePlayer)
    {
        CleanContainer();
        state = State.CONFRONTING;
        bool opponentRolled = false;

        List<Hit> hitListActive = new List<Hit>();

        ResolutionDiceElement rde = Utility.Instance.CreateObject(diceElementPrefab, elementsContainer).GetComponent<ResolutionDiceElement>();
        rde.Initialize(activePlayer.GetActiveModel().character.sprite, activePlayer.GetActiveModel().strikeValue, delegate
        {
            if (opponentRolled)
                state = State.CONFRONTING_DONE;
            opponentRolled = true;
        });
        Dice[] dice = rde.GetDice();

        for (int i = 0; i < dice.Length; i++)
        {
             hitListActive.Add(new Hit { isCritical = dice[i].GetResult() == 1, value = dice[i].GetResult()});
        }

        ResolutionDiceElement rde2 = Utility.Instance.CreateObject(diceElementPrefab, elementsContainer).GetComponent<ResolutionDiceElement>();
        rde2.Initialize(reactivePlayer.GetActiveModel().character.sprite, reactivePlayer.GetActiveModel().strikeValue, delegate
        {
            if (opponentRolled)
                state = State.CONFRONTING_DONE;
            opponentRolled = true;
        });
        Hit reactiveHit = new Hit { isCritical = rde2.GetDice()[0].GetResult() == 1, value = rde2.GetDice()[0].GetResult() };

        int[] wins = { 0, 0 };

        foreach (Hit h in hitListActive)
        {
            if (h.isCritical || (h.value > reactiveHit.value && h.value <= activePlayer.GetActiveModel().character.Offense))
                wins[0]++;
        }
        if (reactiveHit.isCritical || (wins[0] == 0 && reactiveHit.value <= reactivePlayer.GetActiveModel().character.Defense))
            wins[1]++;

        Utility.Instance.DoActionWaitUntil(() => state == State.CONFRONTING_DONE, delegate
        {
            if (wins[0] > 0)
            {
                ApplyDamage(activePlayer.GetActiveModel().chosenWeapon.GetWeaponPower(activePlayer), activePlayer.GetActiveModel(), reactivePlayer.GetActiveModel());
                if (wins[1] > 0) //both critical hit
                {
                    Utility.Instance.DoActionWaitUntil(() => state == State.APPLYING_DAMAGE_DONE, delegate
                    {
                        ApplyDamage(reactivePlayer.GetActiveModel().chosenWeapon.GetWeaponPower(reactivePlayer), reactivePlayer.GetActiveModel(), activePlayer.GetActiveModel());
                    });
                }
            }
            else if (wins[1] > 0)
                ApplyDamage(reactivePlayer.GetActiveModel().chosenWeapon.GetWeaponPower(reactivePlayer), reactivePlayer.GetActiveModel(), activePlayer.GetActiveModel());
        });    
    }

    void CleanContainer()
    {
        Debug.Log(state);

        foreach (Transform child in elementsContainer)
        {
            Destroy(child.gameObject);
        }
    }
    struct Hit
    {
        public bool isCritical ;
        public int value;
    }

    enum State
    {
        IDLE,
        CALCULATING_HIT,
        CALCULATING_HIT_DONE,
        DODGING,
        DODGING_DONE,
        APPLYING_DAMAGE,
        APPLYING_DAMAGE_DONE,
        CONFRONTING,
        CONFRONTING_DONE,
    }
}
