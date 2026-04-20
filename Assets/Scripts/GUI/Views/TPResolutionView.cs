using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class TPResolutionView : AView
{
    [SerializeField] public TextMeshProUGUI infoText;
    [SerializeField] public GameObject diceElementPrefab;
    [SerializeField] public GameObject questionElementPrefab;
    [SerializeField] public GameObject picElementPrefab;
    [SerializeField] public GameObject inputElementPrefab;
    [SerializeField] public Transform elementsContainer;

    State state;

    List<int> reactions;

    public override void Initialize()
    {
        infoText.text = "";
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);
        UIManager.ActivateBackButton(false);

        UIManager.OverrideNextButton(NextAction());

        state = State.IDLE;
        infoText.text = "";
        CleanContainer();
        Calculate();
    }

    System.Action NextAction()
    {
        int totalActivationPoints = gameManager.players[gameManager.activePlayerIndex].GetTotalActivationPoints();
        bool isNextTurnEnemy = gameManager.IsCurrentPlayerEnemy() && totalActivationPoints > 0;

        return () => UIManager.Show(isNextTurnEnemy ? (totalActivationPoints > 0 ?
                                                                            UIManager.GetView<TPMovementView>() :
                                                                            UIManager.GetView<EndPhaseView>()) :
                                                         (gameManager.IsCurrentPlayerEnemy() ?
                                                                            UIManager.GetView<EndPhaseView>() :
                                                                            UIManager.GetView<TPResolutionEndView>()));
    }

    void Calculate()
    {
        Player activePlayer = gameManager.players[gameManager.activePlayerIndex];
        Player reactivePlayer = gameManager.players[gameManager.activePlayerIndex == 0 ? 1 : 0];

        if (gameManager.isPvP)
        {
            PlayerDecision(activePlayer, reactivePlayer);
        }
        else
        {
            if (gameManager.IsCurrentPlayerEnemy())
            {
                Enemy enemy = (Enemy)((EnemyAI)activePlayer).GetActiveModel().character;

                enemy.behaviour.Active(this, (EnemyAI)activePlayer, reactivePlayer,
                    () => PlayerDecision(activePlayer, reactivePlayer));
            }
            else
            {
                Enemy enemy = (Enemy)((EnemyAI)reactivePlayer).GetActiveModel().character;
                enemy.behaviour.Reactive(this, activePlayer, (EnemyAI)reactivePlayer,
                    () => PlayerDecision(activePlayer, reactivePlayer));
            }
        }
    }

    void PlayerDecision(Player player, Player otherPlayer)
    {
        reactions = new List<int>(otherPlayer.activeCharacters);

        switch (player.GetActiveModel().action)
        {
            case Model.PlayerAction.Attack:

                bool isEnemy = player.GetType() == typeof(EnemyAI);
                bool isDefendingEnemy = otherPlayer.GetType() == typeof(EnemyAI);
                bool isCorrectTarget = otherPlayer.IsOneOfTheActiveCharacters(player.relatedCharacterIndex);
                if (isCorrectTarget)
                {
                    otherPlayer.SetActiveCharacter(player.relatedCharacterIndex);
                    reactions.Remove(player.relatedCharacterIndex);
                }

                if (isCorrectTarget && otherPlayer.GetActiveModel().action == Model.PlayerAction.Attack)
                {
                    PerformConfrontation(player, otherPlayer, isEnemy, isDefendingEnemy);
                    break;
                }

                PerformAttack(player, otherPlayer);
                break;
            case Model.PlayerAction.Assist:
                state = State.IDLE;
                infoText.text = "Nothing happened";
                break;
            case Model.PlayerAction.Dodge:
                state = State.IDLE;
                if (!otherPlayer.IsAnyPerforming(Model.PlayerAction.Attack))
                    DodgeMovement(player.GetActiveModel());
                break;
            case Model.PlayerAction.Deathblow:
                Deathblow(player.GetActiveModel(), otherPlayer.party[player.relatedCharacterIndex]);
                break;
            case Model.PlayerAction.None:
                state = State.IDLE;
                infoText.text = "Nothing happened";
                break;
        }

        StartCoroutine(PlayReactions(reactions, player, otherPlayer));      
    }

    IEnumerator PlayReactions(List<int> reactions, Player player, Player otherPlayer)
    {
        foreach (int i in reactions)
        {
            if (state == State.IDLE)
            {
                state = State.DECIDING;
                otherPlayer.SetActiveCharacter(i);
                ReactivePlayerDecision(player, otherPlayer);
                
            }
            else
            {
                while (state != State.IDLE)
                    yield return new WaitForSeconds(0.1f);

                state = State.DECIDING;
                otherPlayer.SetActiveCharacter(i);
                UIManager.ActivateNextButton(true);

                UIManager.OverrideNextButton(delegate
                {
                    UIManager.ActivateNextButton(false);
                    ReactivePlayerDecision(player, otherPlayer);
                });
            }         
        }
        Utility.Instance.DoActionWaitUntil(() => state == State.IDLE, delegate
        {
            UIManager.OverrideNextButton(NextAction());
            UIManager.ActivateNextButton(true);
        });
    }
    void ReactivePlayerDecision(Player player, Player otherPlayer)
    {
        switch (otherPlayer.GetActiveModel().action)
        {
            case Model.PlayerAction.Attack:
                PerformAttack(otherPlayer, player);
                break;
            case Model.PlayerAction.Dodge:
                //state = State.IDLE;
                DodgeMovement(otherPlayer.GetActiveModel());
                break;
            case Model.PlayerAction.Assist:
                state = State.IDLE;
                break;
            case Model.PlayerAction.Deathblow:
                Deathblow(otherPlayer.GetActiveModel(), player.party[otherPlayer.relatedCharacterIndex]);
                break;
        }
    }
    int PerformDodge(Model dodgingModel, bool inLoS, int dodgeCount, bool isEnemy)
    {
        state = State.DODGING;
        CleanContainer();
        infoText.text = isEnemy ? dodgingModel.character.name + " is performing a dodge." : 
                                "Roll to perform a dodge.";
        int dodgePerformed = 0;

        DiceElement rde = Utility.Instance.CreateObject(diceElementPrefab, elementsContainer).GetComponent<DiceElement>();
        rde.Initialize(dodgingModel.character.sprite, dodgeCount, delegate
        {
            state = State.DODGING_DONE;
        }, isEnemy);
        if (rde.GetDice()[0].GetResult() <= dodgingModel.character.Agility / (inLoS ? 2 : 1))
            dodgePerformed++;
        return dodgePerformed;
    }
    void DodgeMovement(Model dodgingModel)
    {
        if (dodgingModel.state == Model.State.DEAD || dodgingModel.state == Model.State.INCAPACITATED)
        {
            infoText.text = "Nothing happened";
            return;
        }
        state = State.DODGING;
        CleanContainer();
        infoText.text = dodgingModel.character.name + " can move up to " + (dodgingModel.character.Speed / 2) + " inches to any direction.";
        PicElement pe = Utility.Instance.CreateObject(picElementPrefab, elementsContainer).GetComponent<PicElement>();
        pe.Initialize(dodgingModel.character.sprite);
        Utility.Instance.DoActionAfter(0.1f, () => state = State.IDLE);
    }

    void PerformAttack(Player attackingPlayer, Player defendingPlayer, bool isDone = true)
    {
        bool inLoS = true; // TODO
        bool isCorrectTarget = defendingPlayer.IsOneOfTheActiveCharacters(attackingPlayer.relatedCharacterIndex);
        bool isEnemy = attackingPlayer.GetType() == typeof(EnemyAI);
        bool isDefendingEnemy = defendingPlayer.GetType() == typeof(EnemyAI);
        string attackingName = attackingPlayer.GetActiveModel().character.name;
        string defendingName = defendingPlayer.activeCharacters.Count > 0 ? defendingPlayer.GetActiveModel().character.name : ""; 


        List<Hit> hits = CalculateHits(attackingPlayer, isEnemy, defendingPlayer);

        Utility.Instance.DoActionWaitUntil(() => state == State.CALCULATING_HIT_DONE,
            delegate
            {
                if (hits.Count == 0)
                {
                    infoText.text = attackingName + " failed to attack!";
                    state = State.IDLE;
                    return;
                }

                int nonCriticals = 0;
                int dodged = 0;
                foreach (Hit hit in hits)
                    if (!hit.isCritical) nonCriticals++;

                if (isCorrectTarget && nonCriticals > 0 &&
                    defendingPlayer.GetActiveModel().action == Model.PlayerAction.Dodge)
                {
                    dodged = PerformDodge(defendingPlayer.GetActiveModel(), inLoS, nonCriticals, isDefendingEnemy);
                    

                    Utility.Instance.DoActionWaitUntil(() => state == State.DODGING_DONE, delegate
                    {
                        if (dodged == hits.Count)
                        {
                            state = State.IDLE;
                            infoText.text = defendingName + " dodged succesfully.";
                        }
                        else
                        {
                            if (dodged == 0)
                                infoText.text =  defendingName + " couldn't dodge any of them.";
                            else
                                infoText.text = defendingName + " couldn't dodge all of them.";
                            Utility.Instance.DoActionAfter(1f, () =>
                                ApplyDamage(attackingPlayer, defendingPlayer, hits.Count - dodged, isEnemy, isDone));
                        }
                    });
                }
                else 
                {
                    ApplyDamage(attackingPlayer, defendingPlayer, hits.Count, isEnemy, isDone);
                }
            });
    }


    List<Hit> CalculateHits(Player player, bool isEnemy, Player defendingPlayer)
    {
        CleanContainer();
        state = State.CALCULATING_HIT;

        Model attackingModel = player.GetActiveModel();

        List<Hit> hitList = new List<Hit>();
        int friendlyFireCount = 0;

        InputElement ie = CheckRange(player, defendingPlayer);
        Utility.Instance.DoActionWaitUntil(() => !ie || ie.IsFilled(), delegate
        {
            infoText.text = attackingModel.character.name + " is attacking. " + (isEnemy ? "" : "Roll to decide whether it's successful.");
            if (ie != null) Destroy(ie.gameObject);

            //attack rolls
            DiceElement rde = Utility.Instance.CreateObject(diceElementPrefab, elementsContainer).GetComponent<DiceElement>();
            Debug.Log(attackingModel.strikeValue);
            rde.Initialize(attackingModel.character.sprite, attackingModel.strikeValue, delegate
            {
                if (state != State.FRIENDLY_FIRE)
                    state = State.CALCULATING_HIT_DONE;
                else
                {
                    infoText.text = "You hit an allied model. Roll to save.";
                    Model firedModel = player.party[attackingModel.friendlyFireIndex];
                    bool saved = true;

                    rde.Initialize(firedModel.character.sprite, friendlyFireCount, delegate
                    {
                        infoText.text = saved ? "You saved!" : firedModel.character.name + " went into panic state!";
                        Utility.Instance.DoActionAfter(1f, () => state = State.CALCULATING_HIT_DONE);
                    }, isEnemy);
                    Dice[] dice = rde.GetDice();
                    foreach (Dice d in dice)
                    {
                        if (d.GetResult() > firedModel.character.Morale)
                        {
                            firedModel.SetState(Model.State.PANICKED);
                            saved = false;
                        }
                    }
                }
            }, isEnemy);
            Dice[] dice = rde.GetDice();

            for (int i = 0; i < dice.Length; i++)
            {
                bool isAttackSuccesful = dice[i].GetResult() <= ((attackingModel.chosenWeapon.type == Weapon.WeaponType.Ranged) ?
                                                                attackingModel.chosenWeapon.GetAccuracy(player, ie.GetValue()) :
                                                                ((player == gameManager.players[gameManager.activePlayerIndex] ? attackingModel.character.Offense : attackingModel.character.Defense)));
                if (dice[i].GetResult() > 16 &&
                    attackingModel.chosenWeapon.type == Weapon.WeaponType.Ranged &&
                    attackingModel.friendlyFireIndex >= 0)
                {
                    friendlyFireCount++;
                    state = State.FRIENDLY_FIRE;
                }
                else if (isAttackSuccesful)
                {
                    hitList.Add(new Hit
                    {
                        isCritical = dice[i].GetResult() == 1,
                    });
                }

            }
        });
           
        return hitList;
    }

    InputElement CheckRange(Player attackingPlayer, Player attackedPlayer)
    {
        if (attackingPlayer.GetActiveModel().chosenWeapon.type == Weapon.WeaponType.Ranged)
        {
            InputElement ie = Utility.Instance.CreateObject(inputElementPrefab, elementsContainer).GetComponent<InputElement>();
            ie.Initialize(attackingPlayer.GetActiveModel().character.sprite, attackedPlayer.GetActiveModel().character.sprite);
            infoText.text = "What is the distance between the models?";
            return ie;
        }
        return null;
    }

    void ApplyDamage(Player attackingPlayer, Player attackedPlayer, int rolls, bool isEnemy = false, bool isDone = true)
    {
        CleanContainer();
        state = State.APPLYING_DAMAGE;

        int weaponPower = attackingPlayer.GetActiveModel().chosenWeapon.GetWeaponPower(attackingPlayer);
        Model attackingModel = attackingPlayer.GetActiveModel();
        Model attackedModel = attackedPlayer.party[attackingPlayer.relatedCharacterIndex];

        infoText.text = (isEnemy ? attackingModel.character.name + " is rolling " : "Roll") + " for damage.";

        //damage roll
        DiceElement rde = Utility.Instance.CreateObject(diceElementPrefab, elementsContainer).GetComponent<DiceElement>();
        rde.Initialize(attackingModel.character.sprite, rolls, delegate
        {
            state = isDone ? State.IDLE : State.ATTACK_DONE;

            int wounds = 0;
            for (int i = 0; i < rolls; i++)
            {
                if (rde.GetDice()[i].GetResult() <= weaponPower - attackedModel.character.Armor)
                    wounds++;
            }
            if (wounds > 0)
            {
                Model.State modelState = attackedModel.AddWound();
                attackedPlayer.CheckForBrokenMorale();

                if (modelState == Model.State.DEAD)
                {
                    infoText.text = attackedModel.character.name + " is already dead.";
                    return;
                }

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
        }, isEnemy);      
    }

    void PerformConfrontation(Player activePlayer, Player reactivePlayer, bool isEnemy, bool isDefendingEnemy)
    {
        CleanContainer();
        state = State.CONFRONTING;
        bool opponentRolled = false;
        infoText.text = "You are confronting each other. Roll to find out who wins.";

        List<Hit> hitListActive = new List<Hit>();

        DiceElement rde = Utility.Instance.CreateObject(diceElementPrefab, elementsContainer).GetComponent<DiceElement>();
        rde.Initialize(activePlayer.GetActiveModel().character.sprite, activePlayer.GetActiveModel().strikeValue, delegate
        {
            if (opponentRolled)
                state = State.CONFRONTING_DONE;
            opponentRolled = true;
        }, isEnemy);
        Dice[] dice = rde.GetDice();

        for (int i = 0; i < dice.Length; i++)
        {
             hitListActive.Add(new Hit { isCritical = dice[i].GetResult() == 1, value = dice[i].GetResult()});
        }

        DiceElement rde2 = Utility.Instance.CreateObject(diceElementPrefab, elementsContainer).GetComponent<DiceElement>();
        rde2.Initialize(reactivePlayer.GetActiveModel().character.sprite, reactivePlayer.GetActiveModel().strikeValue, delegate
        {
            if (opponentRolled)
                state = State.CONFRONTING_DONE;
            opponentRolled = true;
        }, isDefendingEnemy);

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
                ApplyDamage(activePlayer, reactivePlayer, wins[0], isEnemy, wins[1] <= 0);
                if (wins[1] > 0) //both critical hit
                {
                    infoText.text = "Both of them were critical hits so you will both hit. \n Roll to apply damage.";
                    Utility.Instance.DoActionWaitUntil(() => state == State.ATTACK_DONE, delegate
                    {
                        infoText.text = "Now the other player.";
                        ApplyDamage( reactivePlayer, activePlayer, wins[1], isDefendingEnemy);
                    });
                }
            }
            else if (wins[1] > 0)
                ApplyDamage(reactivePlayer, activePlayer, wins[1], isDefendingEnemy);
            else
            {
                infoText.text = "No one hit!";
                state = State.IDLE;
            }
        });    
    }

    void Deathblow(Model attackingModel, Model target)
    {
        CleanContainer();
        state = State.DEATHBLOW;

        infoText.text = attackingModel.character.name + " performed a deathblow and " + target.character.name + " died.";
        target.SetState(Model.State.DEAD);
        state = State.IDLE;

        /*QuestionElement rqe = Utility.Instance.CreateObject(questionElementPrefab, elementsContainer).GetComponent<QuestionElement>();
        rqe.Initialize("Are you still in base contact with " + target.character.name + " ?", attackingModel.character.sprite, delegate
        { // yes
            Destroy(rqe.gameObject);
            infoText.text = target.character.name + " died...";
            target.SetState(Model.State.DEAD);
            state = State.IDLE;
        }, delegate
        { // no
            infoText.text = "Nothing happened.";
            state = State.IDLE;
        });*/
    }

    void CleanContainer()
    {
        Utility.Instance.CleanUp(elementsContainer);
    }
    struct Hit
    {
        public bool isCritical ;
        public int value;
    }

    enum State
    {
        IDLE,
        DECIDING,
        CALCULATING_HIT,
        CALCULATING_HIT_DONE,
        DODGING,
        DODGING_DONE,
        APPLYING_DAMAGE,
        ATTACK_DONE,
        CONFRONTING,
        CONFRONTING_DONE,
        FRIENDLY_FIRE,
        FRIENDLY_FIRE_DONE,
        DEATHBLOW,
    }
}
