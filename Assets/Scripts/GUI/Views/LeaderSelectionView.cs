using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeaderSelectionView : AView
{
    [SerializeField] PlayerPic[] playerPics;

    public override void Initialize()
    {
        for (int i = 0; i < playerPics.Length; i++)
        {
            playerPics[i].Initialize(characterManager.GetPartyLeader(i).sprite);
        }
    }
}
