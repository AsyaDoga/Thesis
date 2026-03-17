using UnityEngine;

public abstract class CarouselView : AView
{
    [SerializeField] protected Transform container;
    [SerializeField] protected GameObject playerPicPrefab;
    [SerializeField] protected GameObject playerModelsPrefab;
}