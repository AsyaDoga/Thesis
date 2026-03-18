
using System;
using TMPro;
using UnityEngine;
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

    void Start()
    {
        isSnapped = false;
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
}