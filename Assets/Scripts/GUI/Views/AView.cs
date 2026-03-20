using UnityEngine;

public abstract class AView : MonoBehaviour
{
    [SerializeField] protected GameObject playerPicPrefab;

    protected GameManager gameManager;
    protected CharacterManager characterManager;
    protected EnemyManager enemyManager;

    public abstract void Initialize();

    public void Set()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        try { characterManager = GameObject.Find("CharacterManager").GetComponent<CharacterManager>(); } catch {  };
        try { enemyManager = GameObject.Find("EnemyManager").GetComponent<EnemyManager>(); } catch { };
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
