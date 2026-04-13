
using System;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;


public class Carousel : MonoBehaviour
{
    public TextMeshProUGUI text;

    [Header("Content Vieport")]
    public ScrollRect scrollRect;
    public RectTransform contentArea;
    public HorizontalLayoutGroup HLG;
    public RectTransform sampleListItem;

    [Header("Page Settings")]
    public float swipeThreshold = 50f;
    public float snapForce;

    private bool isSnapped;
    private float snapSpeed;
    private int chosenPicCount;

    void Start()
    {
        isSnapped = false;
        Reset();
    }

    void Update()
    {
        int currentItem = Mathf.RoundToInt((0 - contentArea.localPosition.x / (sampleListItem.rect.width + HLG.spacing))); 

        if (!Input.GetMouseButton(0) && !isSnapped)
        {
            scrollRect.velocity = Vector2.zero;
            snapSpeed += snapForce * Time.deltaTime;
            contentArea.localPosition = new Vector3(
                        Mathf.MoveTowards(contentArea.localPosition.x, 0 - (currentItem * (sampleListItem.rect.width + HLG.spacing)), snapSpeed),
                        contentArea.localPosition.y,
                        contentArea.localPosition.z);

            if (contentArea.localPosition.x == 0 - (currentItem * (sampleListItem.rect.width + HLG.spacing)))
                isSnapped = true;
        }

        if (contentArea.localPosition.x != 0 - (currentItem * (sampleListItem.rect.width + HLG.spacing)))
        {
            isSnapped = false;
        }

    }

    public void SetText(String text)
    {
        this.text.text = text; 
    }

    public bool HandleSelection(PlayerPic pic, bool moreThanOne = false)
    {
        if (!pic.IsSelected()) chosenPicCount++;

        if (!moreThanOne)
        {
            foreach (Transform child in contentArea)
            {
                PlayerPic p = child.GetComponent<PlayerPic>();
                if (p != pic)
                {
                    if (p.IsSelected()) chosenPicCount--;
                    p.SetSelected(false);
                }
            }
        }

        if (pic.IsSelected()) chosenPicCount--;

        bool isAdding = !pic.IsSelected();
        pic.SetSelected(isAdding);
        return isAdding;
    }

    public bool HasChosenAtLeastOne()
    {
        return chosenPicCount > 0;
    }
    public List<PlayerPic> GetSelectedPics()
    {
        List<PlayerPic> list = new List<PlayerPic>();
        foreach (Transform child in contentArea)
            if (child.GetComponent<PlayerPic>().IsSelected())
                list.Add(child.GetComponent<PlayerPic>());
        return list;
    }

    public void Reset()
    {
        chosenPicCount = 0;
    }
}