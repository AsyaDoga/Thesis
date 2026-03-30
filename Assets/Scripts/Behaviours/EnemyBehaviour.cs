using System;
using System.ComponentModel;
using UnityEngine;


[Serializable]
public abstract class EnemyBehaviour
{
    public abstract void Active(TPResolutionView view, Player player, EnemyAI enemy, Action afterAction);
    public abstract void Reactive(TPResolutionView view, Player player, EnemyAI enemy, Action afterAction);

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
