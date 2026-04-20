
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InputElement : MonoBehaviour
{
    [SerializeField] TMP_InputField input;
    [SerializeField] PlayerPic playerPic1;
    [SerializeField] PlayerPic playerPic2;
    [SerializeField] Button button;

    bool isClicked;
    public void Initialize(Sprite sprite1, Sprite sprite2)
    {
        isClicked = false;
        playerPic1.Initialize(sprite1);
        playerPic2.Initialize(sprite2);
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => isClicked = true);
    }
    public bool IsFilled()
    {
        return isClicked && !string.IsNullOrWhiteSpace(input.text) && int.TryParse(input.text, out int result); ;
    }
    public int GetValue()
    {
        return Int32.Parse(input.text); 
    }
}
