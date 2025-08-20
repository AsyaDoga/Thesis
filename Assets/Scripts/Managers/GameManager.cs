using UnityEditor.Playables;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject gridPrefab;

    private GridManager gridManager;

    public Button reshuffleButton;

    public void Start()
    {
        CreateNewMap();

        reshuffleButton.onClick.RemoveAllListeners();
        reshuffleButton.onClick.AddListener(ButtonClickAction);
    }

    private void CreateNewMap()
    {
        gridManager = Utility.Instance.CreateObject(gridPrefab).GetComponent<GridManager>();
        Utility.Instance.DoActionAfter(0.1f, () => gridManager.Initialize());
    }

    private void ButtonClickAction()
    {
        gridManager.Reset();
        gridManager.CreateNewGrid();
    }
}