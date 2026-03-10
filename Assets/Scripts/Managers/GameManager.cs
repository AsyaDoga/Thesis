using Unity.VisualScripting;
using UnityEditor.Playables;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    [HideInInspector]public const int MAIN_MENU_SCENE_NO = 0;
    [HideInInspector] public const int MAP_SCENE_NO = 1 ;
    [HideInInspector] public const int TUTORIAL_SCENE_NO = 2;
    [HideInInspector] public const int GUIDANCE_SCENE_NO = 3;

    [HideInInspector] public int MainMenuSceneNo() => MAIN_MENU_SCENE_NO;
    [HideInInspector] public int MapSceneNo() => MAP_SCENE_NO;
    [HideInInspector] public int TutorialSceneNo() => TUTORIAL_SCENE_NO;
    [HideInInspector] public int GuidanceSceneNo() => GUIDANCE_SCENE_NO;

    [Header("Prefabs")]
    GameObject gridPrefab;
    

    public void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void Update()
    {
    }

    void LoadNextPhase()
    {
        switch (SceneManager.GetActiveScene().buildIndex)
        {
            case MAIN_MENU_SCENE_NO:
                break;
            case MAP_SCENE_NO:
                CreateNewMap();
                break;
            case TUTORIAL_SCENE_NO:
                break;
            case GUIDANCE_SCENE_NO:
                break;
        }
    }

    private void CreateNewMap()
    {
        GridManager gridManager = Utility.Instance.CreateObject(gridPrefab).GetComponent<GridManager>();
        Utility.Instance.DoActionAfter(0.1f, () => gridManager.Initialize());
    }
}