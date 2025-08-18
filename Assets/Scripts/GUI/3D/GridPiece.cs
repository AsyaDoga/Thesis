using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridPiece : MonoBehaviour
{
    public Transform piece;
    public MeshRenderer meshRenderer;
    public GameObject pieceUIprefab;
    
    public void ScalePiece(Vector3 scales)
    {
        piece.transform.localPosition = Utility.Instance.Multiply(piece.transform.localPosition, scales);
        piece.transform.localScale = scales * 0.1f;
    }

    public void AddUI()
    {
        Utility.Instance.CreateObject(pieceUIprefab, transform);
    }

    public void SetMaterial(Material material)
    {
        meshRenderer.materials = new Material[1] { material }; ;
    }
}