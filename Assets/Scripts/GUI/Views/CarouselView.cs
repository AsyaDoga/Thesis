using System.Collections.Generic;
using UnityEngine;

public abstract class CarouselView : AView
{
    [SerializeField] protected Transform container;
    [SerializeField] protected GameObject playerPicPrefab;
    [SerializeField] protected GameObject playerModelsPrefab;

    [HideInInspector] protected List<Player> players;
    protected int GetPlayerCount()
    {
        return gameManager.players.Length;
    }

    protected void CheckForNextScreen()
    {
        if (GetPlayerCount() == 1)
            UIManager.ActivateNextButton(true);

        int checkedCount = 0;
        foreach (Transform t in container)
            checkedCount += t.gameObject.GetComponent<Carousel>().HasChosenAtLeastOne() ? 1 : 0;

        UIManager.ActivateNextButton(checkedCount == GetPlayerCount());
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