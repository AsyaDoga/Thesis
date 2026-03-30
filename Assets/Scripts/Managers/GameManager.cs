using Unity.VisualScripting;
using UnityEditor.Playables;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [HideInInspector]public const int MAIN_MENU_SCENE_NO = 0;
    [HideInInspector] public const int MAP_SCENE_NO = 1 ;
    [HideInInspector] public const int TUTORIAL_SCENE_NO = 2;
    [HideInInspector] public const int GUIDANCE_SCENE_NO = 3;

    [HideInInspector] public int MainMenuSceneNo() => MAIN_MENU_SCENE_NO;
    [HideInInspector] public int MapSceneNo() => MAP_SCENE_NO;
    [HideInInspector] public int TutorialSceneNo() => TUTORIAL_SCENE_NO;
    [HideInInspector] public int GuidanceSceneNo() => GUIDANCE_SCENE_NO;

    [Header("Prefabs")]
    public GameObject gridPrefab;

    [HideInInspector] public int startingPlayerIndex;
    [HideInInspector] public int activePlayerIndex;
    [HideInInspector] public int initiativeCheckWinnerIndex;

    [HideInInspector] public bool isTutorial;
    [HideInInspector] public bool isPvP;
    [HideInInspector] public bool isReacting;

    [HideInInspector] public Player[] players;

    private GridManager gridManager;

    public void Start()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(this.gameObject);
        }
    }

    public void Update()
    {
    }

    public void LoadNextPhase()
    {
        //! depreciated
        /*switch (SceneManager.GetActiveScene().buildIndex)
        {
            case MAIN_MENU_SCENE_NO:
                break;
            case MAP_SCENE_NO:
                break;
            case TUTORIAL_SCENE_NO:
                break;
            case GUIDANCE_SCENE_NO:
                break;
        }*/
        
        isTutorial = SceneManager.GetActiveScene().buildIndex == TUTORIAL_SCENE_NO;
        if (isTutorial) SetPlayers(2);
    }

    public void CreateNewMap()
    {
        if (gridManager == null) gridManager = Utility.Instance.CreateObject(gridPrefab).GetComponent<GridManager>();
        Utility.Instance.DoActionAfter(Time.deltaTime, () => gridManager.Initialize());
    }

    public void SetPlayers(int playerCount)
    {
        isPvP = playerCount == 2;

        players = new Player[2];

        for (int i = 0; i < playerCount; i++)
        {
            players[i] = isTutorial ? new Player(GameObject.Find("CharacterManager").GetComponent<CharacterManager>().GetTutorialCharacters(i))
                                    : new Player();
        }
    }

    public bool IsCurrentPlayerEnemy()
    {
        Debug.Log(activePlayerIndex);
        Debug.Log(players[activePlayerIndex].GetType() == typeof(EnemyAI));
        return players[activePlayerIndex].GetType() == typeof(EnemyAI);
    }
}