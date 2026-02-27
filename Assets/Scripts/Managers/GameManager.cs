using Unity.VisualScripting;
using UnityEditor.Playables;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public readonly int MAIN_MENU_SCENE_NO = 0;
    public readonly int MAP_SCENE_NO = 1 ;
    public readonly int TUTORIAL_SCENE_NO = 2;
    public readonly int GUIDANCE_SCENE_NO = 2;

    public GameObject gridPrefab; 

    private GridManager gridManager;

    //! this will be removed from here later
    public Button reshuffleButton;

    public void Start()
    {
        DontDestroyOnLoad(gameObject);
        //! this will be removed from here later
        //.....
        //CreateNewMap();

        //reshuffleButton.onClick.RemoveAllListeners();
        //reshuffleButton.onClick.AddListener(ButtonClickAction);
        //.....
    }

    public void Update()
    {
        if (Input.GetMouseButtonDown(0)){
            RaycastHit2D hit;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (hit = Physics2D.Raycast(ray.origin, new Vector2(0, 0)))
                Debug.Log(hit.collider.name);
          
        }
    }

    private void CreateNewMap()
    {
        gridManager = Utility.Instance.CreateObject(gridPrefab).GetComponent<GridManager>();
        Utility.Instance.DoActionAfter(0.1f, () => gridManager.Initialize());
    }

    //! this will be removed from here later
    private void ButtonClickAction()
    {
        gridManager.Reset();
        gridManager.CreateNewGrid();
    }
}