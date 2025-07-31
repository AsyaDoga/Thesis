using UnityEditor.Playables;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject gridPrefab;

    private GridManager gridManager;

    public void Start()
    {
        CreateNewMap();
    }

    private void CreateNewMap()
    {
        gridManager = Utility.Instance.CreateObject(gridPrefab).GetComponent<GridManager>();
        Utility.Instance.DoActionAfter(0.1f, () => gridManager.Initialize());
    }
}
