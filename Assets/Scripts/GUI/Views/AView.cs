using UnityEngine;

public abstract class AView : MonoBehaviour
{
    protected GameManager gameManager;
    protected CharacterManager characterManager;

    public abstract void Initialize();

    public void Set()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        try { characterManager = GameObject.Find("CharacterManager").GetComponent<CharacterManager>(); } catch { Debug.Log("oh no"); };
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
