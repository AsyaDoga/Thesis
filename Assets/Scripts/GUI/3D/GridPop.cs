using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GridPop : MonoBehaviour
{
    GridPieceUI gridPieceUI;
    bool mouseOver;
    public void Initalize(GridPieceUI gridPieceUI, string name)
    {
        this.gridPieceUI = gridPieceUI;
        gridPieceUI.Popup.gameObject.SetActive(false);  
        gridPieceUI.text.text = name;
    }
    public void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0) && gridPieceUI != null)
        {
            mouseOver = true;
            gridPieceUI.Popup.gameObject.SetActive(true);
        }
    }

    public void Update()
    {
        if (!mouseOver)   gridPieceUI.Popup.gameObject.SetActive(false);
        if (Input.GetMouseButtonUp(0))
        {
            mouseOver = false;
        }

    }
}
