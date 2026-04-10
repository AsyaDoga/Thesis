using System;
using System.ComponentModel;
using UnityEngine;


[Serializable]
public abstract class EnemyBehaviour
{
    protected abstract void move(TPMovementView view, EnemyAI enemy, Player player, Action afterAction);

    protected abstract void active(TPResolutionView view, EnemyAI enemy, Player player, Action afterAction);
    protected abstract void reactive(TPResolutionView view, Player player, EnemyAI enemy, Action afterAction);

    public virtual void Move(TPMovementView view, EnemyAI enemy, Player player, Action afterAction)
    {
        enemy.ChangeState(EnemyAI.EnemyState.Idle);
        enemy.GetActiveModel().ChangeActivationPoints(-1);
        move(view, enemy, player, afterAction);
    }
    public virtual void Active(TPResolutionView view, EnemyAI enemy, Player player, Action afterAction)
    {
        active(view, enemy, player, afterAction);
    }
    public virtual void Reactive(TPResolutionView view, Player player, EnemyAI enemy, Action afterAction)
    {
        enemy.ChangeState(EnemyAI.EnemyState.Idle);
        reactive(view, player, enemy, afterAction);
    }
    protected void Attack(EnemyAI enemy, int weaponNo)
    {
        enemy.GetActiveModel().SetAction(Model.PlayerAction.Attack);
        enemy.GetActiveModel().SetWeapon(enemy.GetActiveModel().character.weapons[weaponNo]);
        enemy.GetActiveModel().strikeValue = enemy.GetActiveModel().chosenWeapon.strike.Calculate(enemy.GetActiveModel().character.Stamina);

    }
    protected void CleanUp(Transform container)
    {
        Utility.Instance.CleanUp(container);
    }
    protected ResolutionQuestionElement CreateQuestionElement(GameObject prefab, Transform container)
    {
        CleanUp(container);
        ResolutionQuestionElement rqe = Utility.Instance.CreateObject(prefab, container).GetComponent<ResolutionQuestionElement>();
        return rqe;
    }
}
