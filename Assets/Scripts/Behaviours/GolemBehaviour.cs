using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class GolemBehaviour : EnemyBehaviour
{
    protected override void move(TPMovementView view, EnemyAI enemy, Player player, Action afterAction)
    {
        string enemyName = enemy.GetActiveModel().character.name;
        switch(enemy.state)
        {
            case EnemyAI.EnemyState.Idle:
                ResolutionQuestionElement rqe = CreateQuestionElement(view.questionElementPrefab, view.container);
                rqe.Initialize("Is " + enemyName + " engaged with any models?", delegate
                { // yes
                    enemy.ChangeState(EnemyAI.EnemyState.WalkIntoBaseContact);
                    move(view, enemy, player, afterAction);
                }, delegate
                { // no
                    ResolutionQuestionElement rqe = CreateQuestionElement(view.questionElementPrefab, view.container);
                    rqe.Initialize("Has " + enemyName + " a line of sight with any model?", delegate
                    { // yes LoS
                        ResolutionQuestionElement rqe = CreateQuestionElement(view.questionElementPrefab, view.container);
                        rqe.Initialize("Is that model within 3'' of " + enemyName + " ?", delegate
                        { // yes 3''
                            enemy.ChangeState(EnemyAI.EnemyState.WalkIntoBaseContact);
                            move(view, enemy, player, afterAction);
                        }, delegate
                        { // no 3''
                            enemy.ChangeState(EnemyAI.EnemyState.Rotate);
                            move(view, enemy, player, afterAction);
                        });
                    }, delegate
                    { // no LoS
                        enemy.ChangeState(EnemyAI.EnemyState.RunTowardsClosest);
                        move(view, enemy, player, afterAction);
                    });
                });
                return;
            case EnemyAI.EnemyState.WalkIntoBaseContact:
                break;
        }
    }
    protected override void active(TPResolutionView view, EnemyAI enemy, Player player, Action afterAction)
    {
        switch (enemy.state)
        {
            case EnemyAI.EnemyState.Idle:
                break;
            case EnemyAI.EnemyState.WalkIntoBaseContact:
                Attack(enemy, 0);
                break;
        }

        enemy.ChangeState(EnemyAI.EnemyState.Idle);
        afterAction();
    }


    protected override void reactive(TPResolutionView view, Player player, EnemyAI enemy, Action afterAction)
    {
        switch (enemy.state)
        {
            case EnemyAI.EnemyState.Idle:
                if (!enemy.IsOneOfTheActiveCharacters(player.relatedCharacterIndex) ||
                        player.GetActiveModel().action != Model.PlayerAction.Attack)
                    break;

                enemy.ChangeState(EnemyAI.EnemyState.Deciding);

                if (player.GetActiveModel().chosenWeapon.type == Weapon.WeaponType.RangedSpell)
                    DodgeAction(view, player, enemy, afterAction);

                else
                {
                    ResolutionQuestionElement rqe = CreateQuestionElement(view.questionElementPrefab, view.elementsContainer);
                    rqe.Initialize("Is there a line of sight with " + enemy.GetActiveModel().character.name + " ? ", delegate
                    { // yes LoS
                        ResolutionQuestionElement rqe = CreateQuestionElement(view.questionElementPrefab, view.elementsContainer);
                        rqe.Initialize("Is the attacker within 0'' with " + enemy.GetActiveModel().character.name + "?", delegate
                        { // yes
                            Attack(enemy, 0);
                            enemy.ChangeState(EnemyAI.EnemyState.MeleeAttack);
                            reactive(view, player, enemy, afterAction);
                        }, delegate
                        { // no
                            IfMeleeDodgeAction(view, player, enemy, afterAction);
                        });
                    }, delegate
                    { // no LoS
                        IfMeleeDodgeAction(view, player, enemy, afterAction);
                    });
                }           
                return;
            case EnemyAI.EnemyState.Dodge:
                enemy.GetActiveModel().SetAction(Model.PlayerAction.Dodge);
                enemy.ChangeState(EnemyAI.EnemyState.MoveTowardsAttacker);
                reactive(view, player, enemy, afterAction);
                break;
            case EnemyAI.EnemyState.MoveTowardsAttacker:
                CleanUp(view.elementsContainer);
                view.infoText.text = "Move " + enemy.GetActiveModel().character.name + " towards " + player.GetActiveModel().character.name;
                enemy.ChangeState(EnemyAI.EnemyState.Idle);
                break;
            case EnemyAI.EnemyState.MeleeAttack:
                enemy.GetActiveModel().SetAction(Model.PlayerAction.Attack);
                enemy.ChangeState(EnemyAI.EnemyState.Idle);
                break;
        }

       
        if (enemy.state == EnemyAI.EnemyState.Idle || enemy.state == EnemyAI.EnemyState.None)
            afterAction();
    }

    void DodgeAction(TPResolutionView view, Player player, EnemyAI enemy, Action afterAction)
    {
        enemy.ChangeState(EnemyAI.EnemyState.Dodge);
        reactive(view, player, enemy, afterAction);
    }
    void IfMeleeDodgeAction(TPResolutionView view, Player player, EnemyAI enemy, Action afterAction)
    {
        if (player.GetActiveModel().chosenWeapon.type == Weapon.WeaponType.Melee)
            DodgeAction(view, player, enemy, afterAction);
        else
        {
            enemy.ChangeState(EnemyAI.EnemyState.None);
            reactive(view, player, enemy, afterAction);
        }
    }
}
