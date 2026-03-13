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
    public GameObject chManagerPrefab;

    [HideInInspector] public int startingPlayerIndex;
    [HideInInspector] public int activePlayerIndex;
    [HideInInspector] public int activePlayerActiveModelIndex;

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

    //! depreciated
    /*public void LoadNextPhase()
    {
        switch (SceneManager.GetActiveScene().buildIndex)
        {
            case MAIN_MENU_SCENE_NO:
                break;
            case MAP_SCENE_NO:
                CreateNewMap();
                break;
            case TUTORIAL_SCENE_NO:
                CreateTutorial();
                break;
            case GUIDANCE_SCENE_NO:
                break;
        }
    }*/

    public void CreateNewMap()
    {
        if (gridManager == null) gridManager = Utility.Instance.CreateObject(gridPrefab).GetComponent<GridManager>();
        Utility.Instance.DoActionAfter(Time.deltaTime, () => gridManager.Initialize());
    }

    public void CreateTutorial()
    {
        /*if (characterManager == null) characterManager = Utility.Instance.CreateObject(chManagerPrefab).GetComponent<CharacterManager>();
        Utility.Instance.DoActionAfter(Time.deltaTime, () => characterManager.Initialize());*/
    }
}