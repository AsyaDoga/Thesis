using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeaderSelectionTutorialView : CarouselView
{
    public override void Initialize()
    {
        Utility.Instance.CreateObject(playerPicPrefab, container).GetComponent<PlayerPic>().Initialize(
            characterManager.GetPartyLeader(0).sprite);
        Utility.Instance.CreateObject(playerPicPrefab, container).GetComponent<PlayerPic>().Initialize(
            characterManager.GetPartyLeader(1).sprite);
    }
}
