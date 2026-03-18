using UnityEngine;

public abstract class CarouselView : AView
{
    [SerializeField] protected Transform container;
    [SerializeField] protected GameObject playerPicPrefab;
    [SerializeField] protected GameObject playerModelsPrefab;

    protected int GetPlayerCount()
    {
        return gameManager.players.Length;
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