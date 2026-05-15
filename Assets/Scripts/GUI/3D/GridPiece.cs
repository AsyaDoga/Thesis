using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridPiece : MonoBehaviour
{
    public Transform piece;
    public MeshRenderer meshRenderer;
    public GameObject pieceUIprefab;

    private GridPieceUI pieceUI;
    [SerializeField] GridPop pop;

    public void ScalePiece(Vector3 scales)
    {
        piece.transform.localPosition = Utility.Instance.Multiply(piece.transform.localPosition, scales);
        piece.transform.localScale = scales * 0.1f;
    }

    public void AddUI(string name)
    {
        pieceUI = Utility.Instance.CreateObject(pieceUIprefab, transform).GetComponent<GridPieceUI>();
        pop.Initalize(pieceUI, name);
    }

    public void SetMaterial(Material material)
    {
        meshRenderer.materials = new Material[1] { material }; 
    }

    public void SetImage(Sprite image, int index)
    {
        pieceUI.images[index].enabled = true;
        pieceUI.images[index].sprite = image;
    }

    
}