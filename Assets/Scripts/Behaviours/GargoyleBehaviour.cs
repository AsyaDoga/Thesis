using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
class GargoyleBehaviour : EnemyBehaviour
{
    bool isNextActionMove;
    public override void Active(TPResolutionView view, Player player, EnemyAI enemy, Action afterAction) 
    { 
    }

    public override void Reactive(TPResolutionView view, Player player, EnemyAI enemy, Action afterAction)
    {
        switch(enemy.state)
        {
            case EnemyAI.EnemyState.Idle:
                if (player.relatedCharacterIndex != enemy.activeCharacterIndex ||
                    player.action != Player.PlayerAction.Attack)
                    break;
               
                enemy.ChangeState(EnemyAI.EnemyState.Deciding);
                ResolutionQuestionElement rqe = CreateQuestionElement(view.questionElementPrefab, view.elementsContainer);
                rqe.Initialize("Is there a line of sight?", delegate
                { // yes LoS
                    ResolutionQuestionElement rqe = CreateQuestionElement(view.questionElementPrefab, view.elementsContainer);
                    rqe.Initialize("Is the attacker within 0'' with " + enemy.GetActiveModel().character.name + "?", delegate
                    { // yes
                        enemy.ChangeState(EnemyAI.EnemyState.Dodge);
                        Reactive(view, player, enemy, afterAction);
                    }, delegate
                    { // no
                        isNextActionMove = true;
                        enemy.ChangeState(EnemyAI.EnemyState.Dodge);
                        Reactive(view, player, enemy, afterAction);
                    });
                }, delegate
                { // no LoS
                    if (player.GetActiveModel().chosenWeapon.type == Weapon.WeaponType.Melee)
                    {
                        isNextActionMove = true;
                        enemy.ChangeState(EnemyAI.EnemyState.Dodge);
                        Reactive(view, player, enemy, afterAction);
                    }
                    else
                        enemy.ChangeState(EnemyAI.EnemyState.Idle);
                });
                break;
            case EnemyAI.EnemyState.Dodge:              
                enemy.SetAction(Player.PlayerAction.Dodge);
                if (isNextActionMove)
                {
                    enemy.ChangeState(EnemyAI.EnemyState.MoveTowardsAttacker);
                    Reactive(view, player, enemy, afterAction);
                }
                else
                    enemy.ChangeState(EnemyAI.EnemyState.Idle);
                break;
            case EnemyAI.EnemyState.MoveTowardsAttacker:
                CleanUp(view.elementsContainer);
                view.infoText.text = "Move " + enemy.GetActiveModel().character.name + " towards " + player.GetActiveModel().character.name;
                enemy.ChangeState(EnemyAI.EnemyState.Idle);
                break;
        }

        if (enemy.state == EnemyAI.EnemyState.Idle)
            Utility.Instance.DoActionAfter(isNextActionMove ? 2f : 0f, afterAction);
    }
}