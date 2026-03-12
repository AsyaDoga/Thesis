using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerPic : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] Image image;

    public void Initialize(System.Action buttonAction)
    {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => buttonAction());
    }

    // TODO fix by adding sprite
    public void Initialize(Sprite sprite, System.Action buttonAction)
    {
        image.sprite = sprite;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => buttonAction());
    }
}
