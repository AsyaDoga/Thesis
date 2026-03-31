using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.Burst.CompilerServices;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class TPResolutionView : AView
{
    [SerializeField] public TextMeshProUGUI infoText;
    [SerializeField] public GameObject diceElementPrefab;
    [SerializeField] public GameObject questionElementPrefab;
    [SerializeField] public Transform elementsContainer;

    State state;

    public override void Initialize()
    {
        infoText.text = "";
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);
        UIManager.ActivateBackButton(false);

        int totalActivationPoints = gameManager.players[gameManager.activePlayerIndex].GetTotalActivationPoints();
        bool isNextTurnEnemy = gameManager.IsCurrentPlayerEnemy() && totalActivationPoints > 0;
        UIManager.OverrideNextButton(() => UIManager.Show(isNextTurnEnemy ? ( totalActivationPoints > 0 ? 
                                                                            UIManager.GetView<TPMovementView>() :
                                                                            UIManager.GetView<EndPhaseView>() ) :
                                                         (gameManager.IsCurrentPlayerEnemy() ? 
                                                                            UIManager.GetView<EndPhaseView>() :
                                                                            UIManager.GetView<TPResolutionEndView>())));

        state = State.IDLE;
        infoText.text = "";
        CleanContainer();
        Calculate();
    }

    void Calculate()
    {
        Player activePlayer = gameManager.players[gameManager.activePlayerIndex];
        Player reactivePlayer = gameManager.players[gameManager.activePlayerIndex == 0 ? 1 : 0];

        if (gameManager.isPvP)
        {
            PlayerDecision(activePlayer, reactivePlayer, false);
            //PlayerDecision(reactivePlayer, activePlayer, true);
        }
        else
        {
            if (gameManager.IsCurrentPlayerEnemy())
            {
                Enemy enemy = (Enemy)((EnemyAI)activePlayer).GetActiveModel().character;

                enemy.behaviour.Active(this, (EnemyAI)activePlayer, reactivePlayer,
                    () => PlayerDecision(activePlayer, reactivePlayer, false));
            }
            else
            {
                Enemy enemy = (Enemy)((EnemyAI)reactivePlayer).GetActiveModel().character;
                enemy.behaviour.Reactive(this, activePlayer, (EnemyAI)reactivePlayer,
                    () => PlayerDecision(activePlayer, reactivePlayer, false));
            }
        }
    }

    void PlayerDecision(Player player, Player otherPlayer, bool reactive)
    {
        Debug.Log(player.GetActiveModel().character.name);
        Debug.Log(player.action);
        switch (player.action)
        {
            case Player.PlayerAction.Attack:
                PerformAttack(player, otherPlayer, reactive);
                break;
            case Player.PlayerAction.Assist:
                UIManager.ActivateNextButton(true);
                infoText.text = "Nothing happened";
                break;
            case Player.PlayerAction.Dodge:
                if (otherPlayer.action != Player.PlayerAction.Attack)
                {
                    infoText.text = "Nothing happened";
                    UIManager.ActivateNextButton(true);
                }
                break;
        }
    }

    int PerformDodge(Model dodgingModel, bool inLoS, int dodgeCount, bool isEnemy)
    {
        CleanContainer();
        infoText.text = isEnemy ? dodgingModel.character.name + " is performing a dodge." : 
                                "Roll to perform a dodge.";
        int dodgePerformed = 0;

        ResolutionDiceElement rde = Utility.Instance.CreateObject(diceElementPrefab, elementsContainer).GetComponent<ResolutionDiceElement>();
        rde.Initialize(dodgingModel.character.sprite, dodgeCount, delegate
        {
            state = State.DODGING_DONE;
        }, isEnemy);
        if (rde.GetDice()[0].GetResult() <= dodgingModel.character.Agility / (inLoS ? 2 : 1))
            dodgePerformed++;
        return dodgePerformed;
    }

    void PerformAttack(Player attackingPlayer, Player defendingPlayer, bool skipConfrontation = false)
    {
        bool inLoS = true; // TODO
        bool isCorrectTarget = defendingPlayer.activeCharacterIndex == attackingPlayer.relatedCharacterIndex;
        bool isEnemy = attackingPlayer.GetType() == typeof(EnemyAI);
        bool isDefendingEnemy = defendingPlayer.GetType() == typeof(EnemyAI);
        string attackingName = attackingPlayer.GetActiveModel().character.name;
        string defendingName = defendingPlayer.GetActiveModel().character.name;


        if (isCorrectTarget &&
            defendingPlayer.action == Player.PlayerAction.Attack)
        {
            if (!skipConfrontation)
                PerformConfrontation(attackingPlayer, defendingPlayer);
            return;
        }

        infoText.text = attackingName + " is attacking. " + ( isEnemy ? "" : "Roll to decide whether it's successful.");
        List<Hit> hits = CalculateHits(attackingPlayer, isEnemy);

        Utility.Instance.DoActionWaitUntil(() => state == State.CALCULATING_HIT_DONE,
            delegate
            {
                if (hits.Count == 0)
                {
                    infoText.text = attackingName + " failed to attack!";
                    UIManager.ActivateNextButton(true);
                    return;
                }

                int nonCriticals = 0;
                int dodged = 0;
                foreach (Hit hit in hits)
                    if (!hit.isCritical) nonCriticals++;

                if (isCorrectTarget && nonCriticals > 0 &&
                    defendingPlayer.action == Player.PlayerAction.Dodge)
                {
                    dodged = PerformDodge(defendingPlayer.GetActiveModel(), inLoS, nonCriticals, isDefendingEnemy);
                    state = State.DODGING;

                    Utility.Instance.DoActionWaitUntil(() => state == State.DODGING_DONE, delegate
                    {
                        if (dodged == hits.Count)
                        {
                            infoText.text = defendingName + " dodged succesfully.";
                            UIManager.ActivateNextButton(true);
                        }
                        else
                        {
                            if (dodged == 0)
                                infoText.text =  defendingName + " couldn't dodge any of them.";
                            else
                                infoText.text = defendingName + " couldn't dodge all of them.";
                            Utility.Instance.DoActionAfter(1f, () =>
                                ApplyDamage(attackingPlayer.GetActiveModel().chosenWeapon.Power.Calculate(attackingPlayer.GetActiveModel().character.Agility),
                                            attackingPlayer.GetActiveModel(),
                                            defendingPlayer.GetActiveModel(),
                                            hits.Count - dodged,
                                            isEnemy));
                        }
                    });
                }
                else 
                {
                    ApplyDamage(attackingPlayer.GetActiveModel().chosenWeapon.Power.Calculate(attackingPlayer.GetActiveModel().character.Agility), 
                        attackingPlayer.GetActiveModel(), 
                        defendingPlayer.party[attackingPlayer.relatedCharacterIndex],
                        hits.Count,
                        isEnemy);
                }
            });
    }


    List<Hit> CalculateHits(Player player, bool isEnemy)
    {
        CleanContainer();
        state = State.CALCULATING_HIT;

        Model attackingModel = player.GetActiveModel();

        List<Hit> hitList = new List<Hit>();

        //attack rolls
        ResolutionDiceElement rde = Utility.Instance.CreateObject(diceElementPrefab, elementsContainer).GetComponent<ResolutionDiceElement>();
        rde.Initialize(attackingModel.character.sprite, attackingModel.strikeValue, delegate
        {
            state = State.CALCULATING_HIT_DONE;
        }, isEnemy);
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

    void ApplyDamage(int weaponPower, Model attackingModel, Model attackedModel, int rolls, bool isEnemy = false)
    {
        CleanContainer();
        state = State.APPLYING_DAMAGE;

        infoText.text = (isEnemy ? attackingModel.character.name + " is rolling " : "Roll") + " for damage.";

        //damage roll
        ResolutionDiceElement rde = Utility.Instance.CreateObject(diceElementPrefab, elementsContainer).GetComponent<ResolutionDiceElement>();
        rde.Initialize(attackingModel.character.sprite, rolls, delegate
        {
            state = State.APPLYING_DAMAGE_DONE;

            int wounds = 0;
            for (int i = 0; i < rolls; i++)
            {
                if (rde.GetDice()[i].GetResult() <= weaponPower - attackedModel.character.Armor)
                    wounds++;
            }
            if (wounds > 0)
            {
                Model.State modelState = attackedModel.AddWound();
                for (int j = 1; j < wounds; j++)
                    modelState = attackedModel.AddWound();
                infoText.text = attackedModel.character.name + " got " + wounds + " wound.";
                if (modelState == Model.State.DEAD)
                    infoText.text += "\nAnd died...";
                else if (modelState == Model.State.INCAPACITATED)
                    infoText.text += "\nAnd became incapacitated. It cannot receive any \nactivation points or react.";
            }
            else 
                infoText.text = "The damage didn't get through the armor.";
            UIManager.ActivateNextButton(true);
        }, isEnemy);      
    }

    void PerformConfrontation(Player activePlayer, Player reactivePlayer)
    {
        CleanContainer();
        state = State.CONFRONTING;
        bool opponentRolled = false;
        infoText.text = "You are confronting each other. Roll to find out who wins.";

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

        bool reactiveBigger = true;
        bool reactiveOk = reactiveHit.value <= reactivePlayer.GetActiveModel().character.Defense;
        if (reactiveOk)
        {
            foreach (Hit h in hitListActive)
                if (reactiveHit.value <= h.value && h.value <= activePlayer.GetActiveModel().character.Offense && !h.isCritical)
                    reactiveBigger = false;
            if (reactiveHit.isCritical || reactiveBigger) wins[1] = 1;
        }
            
        foreach (Hit h in hitListActive)
            if (h.isCritical || (h.value <= activePlayer.GetActiveModel().character.Offense && 
                                (!reactiveOk  || (h.value > reactiveHit.value && !reactiveHit.isCritical) ) ))
                wins[0]++;

        Utility.Instance.DoActionWaitUntil(() => state == State.CONFRONTING_DONE, delegate
        {
            infoText.text = "Roll to apply damage!";

            if (wins[0] > 0)
            {
                ApplyDamage(activePlayer.GetActiveModel().chosenWeapon.GetWeaponPower(activePlayer), activePlayer.GetActiveModel(), reactivePlayer.GetActiveModel(), wins[0]);
                if (wins[1] > 0) //both critical hit
                {
                    infoText.text = "Both of them were critical hits so you will both hit. \n Roll to apply damage.";
                    Utility.Instance.DoActionWaitUntil(() => state == State.APPLYING_DAMAGE_DONE, delegate
                    {
                        infoText.text = "Now the other player.";
                        ApplyDamage(reactivePlayer.GetActiveModel().chosenWeapon.GetWeaponPower(reactivePlayer), reactivePlayer.GetActiveModel(), activePlayer.GetActiveModel(), wins[1]);
                    });
                }
            }
            else if (wins[1] > 0)
                ApplyDamage(reactivePlayer.GetActiveModel().chosenWeapon.GetWeaponPower(reactivePlayer), reactivePlayer.GetActiveModel(), activePlayer.GetActiveModel(), wins[1]);
            else
            {
                infoText.text = "No one hit!";
                UIManager.ActivateNextButton(true);
            }
        });    
    }

    void CleanContainer()
    {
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
