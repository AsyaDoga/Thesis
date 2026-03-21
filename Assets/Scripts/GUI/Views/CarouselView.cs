using System.Collections.Generic;
using UnityEngine;

public abstract class CarouselView : AView
{
    [SerializeField] protected GameObject playerModelsPrefab;
    [SerializeField] protected Transform container;  

    [HideInInspector] protected List<Player> players;
    protected int GetPlayerCount()
    {
        return gameManager.isPvP ? gameManager.players.Length : 1;
    }

    protected virtual void CheckForNextScreen()
    {
        int checkedCount = 0;
        foreach (Transform t in container)
            checkedCount += t.gameObject.GetComponent<Carousel>().HasChosenAtLeastOne() ? 1 : 0;

        UIManager.ActivateNextButton(IsAmountOfActionTakenEnough(checkedCount));
    }
    protected virtual bool IsAmountOfActionTakenEnough(int actionCount)
    {
        return GetPlayerCount() == actionCount;
    }

    public override void DoHide()
    {
        base.DoHide();

        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
    }

}