using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerPic : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] Image image;

    public void Initialize(Sprite sprite, System.Action buttonAction = null)
    {
        image.sprite = sprite;
        button.onClick.RemoveAllListeners();
        if (buttonAction != null) button.onClick.AddListener(() => buttonAction());
    }
}
