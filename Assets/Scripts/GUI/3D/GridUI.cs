using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridUI : MonoBehaviour
{
    public Transform table;
    public GameObject piecePrefab;
    public Transform pieceContainer;

    private const float LENGTH_MULTIPLIER = 1.0f;
    private const float WIDTH_MULTIPLIER = 1.0f;

    private int gridLength;
    private int gridWidth;

    public void Initialize(int gridLength, int gridWidth, ArrayList pieces)
    {
        this.gridLength = gridLength;
        this.gridWidth = gridWidth;

        table.localPosition = new Vector3 (gridLength * LENGTH_MULTIPLIER / 2f, -0.1f, -gridWidth * WIDTH_MULTIPLIER / 2f);
        table.localScale = new Vector3(gridLength * LENGTH_MULTIPLIER, 0.1f, gridWidth * WIDTH_MULTIPLIER);

        DrawPieces(pieces);
    }

    private void DrawPieces(ArrayList pieces)
    {
        foreach (GridManager.MapPiece piece in pieces)
        {
            Vector3 piecePos = new Vector3(piece.sizes.ver_start, 0, -piece.sizes.hor_start);
            GridPiece gp = Utility.Instance.CreateObject(piecePrefab, pieceContainer, piecePos).GetComponent<GridPiece>();
            gp.ScalePiece(new Vector3((piece.sizes.ver_end - piece.sizes.ver_start) * WIDTH_MULTIPLIER, 1f, (piece.sizes.hor_end - piece.sizes.hor_start) * LENGTH_MULTIPLIER));
            gp.SetMaterial(piece.terrain.material);
            gp.AddUI();
        }
    }
}