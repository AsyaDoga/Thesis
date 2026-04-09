using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerPic : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] Image image;
    [SerializeField] GameObject selectedObj;

    [HideInInspector] public int index;

    public void Initialize(Sprite sprite, System.Action buttonAction = null, int index = 0)
    {
        image.sprite = sprite;
        this.index = index;
        SetSelected(false);
        button.onClick.RemoveAllListeners();
        if (buttonAction != null) button.onClick.AddListener(() => buttonAction());
    }

    public void SetSelected(bool selected)
    {
        selectedObj.SetActive(selected);
    }

    public bool IsSelected()
    {
        return selectedObj.activeSelf;
    }
}
