using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UpkeepPhasePlayer : MonoBehaviour
{
    [SerializeField] PlayerPic playerPic;
    [SerializeField] TextMeshProUGUI text;

    public void Initialize(Sprite sprite, int apAmount)
    {
        playerPic.Initialize(sprite);
        text.text = "Place " + apAmount + " tokens next to the model.";
    }
}
