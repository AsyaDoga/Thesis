using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EditableButton : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] TextMeshProUGUI text;

    public void SetText(string text)
    {
        this.text.text = text;
    }

    public void SetAction(Action action)
    {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => action());
    }
}
