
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
    public RectTransform viewport;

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

    Vector3 prevClick = Vector3.zero;
    Vector3 nextClick = Vector3.zero;
    int currentItem;

    void Update()
    {
        float itemWidth = sampleListItem.rect.width;
        int currentIt = Mathf.RoundToInt((0 - contentArea.localPosition.x / (itemWidth + HLG.spacing))); ;

        if (Input.GetMouseButtonDown(0) && CheckMousePosition())
        {
            prevClick = Input.mousePosition;
            currentItem = Mathf.RoundToInt((0 - contentArea.localPosition.x / (itemWidth + HLG.spacing)));
        }
        if (Input.GetMouseButtonUp(0))
        {
            nextClick = Input.mousePosition;
            if (prevClick.x > nextClick.x) currentItem = Math.Min(contentArea.childCount - 1, currentItem + 1);
            if (prevClick.x < nextClick.x) currentItem = Math.Max(0, currentItem - 1);
            if (!CheckMousePosition())
            {
                prevClick = Vector3.zero;
                nextClick = Vector3.zero;
                return;
            }
        }

        if ( !Input.GetMouseButton(0) && !isSnapped)
        {
            Snap();

            if (contentArea.localPosition.x == 0 - (currentItem * (itemWidth + HLG.spacing)))
                isSnapped = true;
        }

        if (CheckMousePosition() && Input.GetMouseButton(0) && contentArea.localPosition.x != 0 - (currentIt * (itemWidth + HLG.spacing)))
        {
            isSnapped = false;
        }

    }

    void Snap()
    {
        scrollRect.velocity = Vector2.zero;
        snapSpeed += snapForce * Time.deltaTime;
        contentArea.localPosition = new Vector3(
                    Mathf.MoveTowards(contentArea.localPosition.x, 0 - (currentItem * (sampleListItem.rect.width + HLG.spacing)), snapSpeed),
                    contentArea.localPosition.y,
                    contentArea.localPosition.z);
    }
    bool CheckMousePosition()
    {
        Vector2 localMousePosition = viewport.InverseTransformPoint(Input.mousePosition);

        if (viewport.rect.Contains(localMousePosition))
        {
            return true;
        }
        return false;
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