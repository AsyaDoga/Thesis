using UnityEngine;

public abstract class AView : MonoBehaviour
{
    [SerializeField] protected GameObject playerPicPrefab;

    protected GameManager gameManager;

    public abstract void Initialize();

    public void Set()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }
    public virtual void DoHide()
    {
        gameObject.SetActive(false);
    }

    public virtual void DoShow(object args)
    {
        gameObject.SetActive(true); 
    }
}
