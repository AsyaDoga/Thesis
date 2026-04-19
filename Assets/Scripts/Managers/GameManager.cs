using Unity.VisualScripting;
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
    [SerializeField] public GameObject gridPrefab;

    [HideInInspector] public int startingPlayerIndex;
    [HideInInspector] public int activePlayerIndex;
    [HideInInspector] public int initiativeCheckWinnerIndex;
    [HideInInspector] public int roundCount;

    [HideInInspector] public bool isTutorial;
    [HideInInspector] public bool isPvP;
    [HideInInspector] public bool isReacting;

    [HideInInspector] public Player[] players;

    [HideInInspector] public EnemyManager enemyManager { get; private set; }
    [HideInInspector] public CharacterManager characterManager { get; private set; }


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
        switch (SceneManager.GetActiveScene().buildIndex)
        {
            case MAIN_MENU_SCENE_NO:
                break;
            case MAP_SCENE_NO:
                break;
            case TUTORIAL_SCENE_NO:
                try { characterManager = GameObject.Find("CharacterManager").GetComponent<CharacterManager>(); } catch { };
                roundCount = 0;
                isTutorial = true;
                SetPlayers(2);
                break;
            case GUIDANCE_SCENE_NO:
                roundCount = 0;
                isTutorial = false;
                try { characterManager = GameObject.Find("CharacterManager").GetComponent<CharacterManager>(); } catch { };
                try { enemyManager = GameObject.Find("EnemyManager").GetComponent<EnemyManager>(); } catch { };
                break;
        }
    }

    public void SetPlayers(int playerCount)
    {
        isPvP = playerCount == 2;

        players = new Player[2];

        for (int i = 0; i < playerCount; i++)
        {
            players[i] = isTutorial ? new Player(characterManager.GetTutorialCharacters(i))
                                    : new Player();
        }
    }

    public bool IsCurrentPlayerEnemy()
    {
        return players[activePlayerIndex].GetType() == typeof(EnemyAI);
    }
}